// ApiCheck: confirms the mod still matches the installed game.
//
//   dotnet run --project tools/ApiCheck -- <path to EggsteinMorePlayers.dll> "<game folder>"
//
// Checks that every game/Photon class, field and method the mod uses exists in the real game DLLs
// with the same type, and that every method the mod patches still exists. Run it after a game update.
// Exit code 0 = all good, 1 = something no longer matches.

using System;
using System.IO;
using System.Linq;
using Mono.Cecil;

static class ApiCheck
{
    static readonly string[] GameAssemblies = { "Assembly-CSharp", "PhotonUnityNetworking", "PhotonRealtime" };

    static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: ApiCheck <EggsteinMorePlayers.dll> <game folder or its _Data/Managed folder>");
            return 2;
        }

        string managed = FindManaged(args[1]);
        if (managed == null) { Console.Error.WriteLine("Couldn't find the game's Managed folder under " + args[1]); return 2; }

        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(managed);
        var plugin = ModuleDefinition.ReadModule(args[0], new ReaderParameters { AssemblyResolver = resolver });
        Func<TypeReference, bool> fromGame = t => GameAssemblies.Contains(t.Scope.Name.Replace(".dll", ""));

        int problems = 0, checkedCount = 0;
        Action<string> Fail = what => { problems++; Console.WriteLine("  MISSING  " + what); };

        Console.WriteLine("Types, fields and methods the mod uses:");
        foreach (var t in plugin.GetTypeReferences().Where(fromGame))
        {
            checkedCount++;
            if (t.Resolve() == null) Fail("type " + t.FullName);
        }
        foreach (var m in plugin.GetMemberReferences().Where(m => fromGame(m.DeclaringType)))
        {
            checkedCount++;
            // Cecil resolves by full signature, so a changed field type or parameter list fails here too.
            if (m is FieldReference f && f.Resolve() == null) Fail($"field {f.DeclaringType.Name}.{f.Name} : {f.FieldType.FullName}");
            if (m is MethodReference mr && mr.Resolve() == null) Fail($"method {mr.FullName}");
        }

        Console.WriteLine("Methods the mod patches:");
        foreach (var type in plugin.Types.SelectMany(AllNested))
        {
            foreach (var attr in type.CustomAttributes.Where(a => a.AttributeType.Name == "HarmonyPatch"))
            {
                var a = attr.ConstructorArguments;
                if (a.Count < 2 || !(a[0].Value is TypeReference target) || !(a[1].Value is string method)) continue;
                checkedCount++;
                var td = target.Resolve();
                if (td == null) { Fail($"patch target type {target.FullName} (used by {type.Name})"); continue; }
                if (!td.Methods.Any(x => x.Name == method)) Fail($"patch target {td.Name}.{method} (used by {type.Name})");
            }
        }

        Console.WriteLine(problems == 0
            ? $"OK: all {checkedCount} checks passed. The mod matches this version of the game."
            : $"FAILED: {problems} of {checkedCount} checks. Update src/Stubs and the patches to match the new game version.");
        return problems == 0 ? 0 : 1;
    }

    static System.Collections.Generic.IEnumerable<TypeDefinition> AllNested(TypeDefinition t) =>
        new[] { t }.Concat(t.NestedTypes.SelectMany(AllNested));

    static string FindManaged(string path)
    {
        if (File.Exists(Path.Combine(path, "Assembly-CSharp.dll"))) return path;
        var m = Path.Combine(path, "Jeffrey Eggstein_Data", "Managed");
        return File.Exists(Path.Combine(m, "Assembly-CSharp.dll")) ? m : null;
    }
}
