// Jeffrey Eggstein — More Players
// A BepInEx 5 plugin that raises the co-op cap from 2 to N players (default 4)
// and fixes the places where the game assumes there is exactly one "other player".
//
// Host only:  the lobby size, and the Level 3 cart-basket referee.
// Everyone:   held items follow the right cursor, shared look-around camera,
//             one flashlight per player, cursor colours, a guest leaving
//             doesn't end the session.

using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EggsteinMorePlayers
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "eggstein.moreplayers";
        public const string NAME = "More Players";
        public const string VERSION = "1.1.0";   // single source of truth: the release workflow reads this

        internal static ManualLogSource Log;

        internal static ConfigEntry<int> MaxPlayers;
        internal static ConfigEntry<bool> KeepPlayingWhenGuestLeaves;
        internal static ConfigEntry<bool> ColourCursors;
        internal static ConfigEntry<KeyCode> InviteKey;
        internal static ConfigEntry<bool> FixCartBaskets;
        internal static ConfigEntry<bool> QuietGameLogs;
        internal static ConfigEntry<bool> HitchLog;

        void Awake()
        {
            Log = Logger;

            MaxPlayers = Config.Bind("General", "MaxPlayers", 4,
                new ConfigDescription("How many players can join a lobby you host. The game normally allows 2. Only the host's setting matters.",
                    new AcceptableValueRange<int>(2, 16)));
            InviteKey = Config.Bind("General", "InviteKey", KeyCode.F6,
                "Host: press this in the lobby to open the Steam invite window again and invite more friends.");
            KeepPlayingWhenGuestLeaves = Config.Bind("General", "KeepPlayingWhenGuestLeaves", true,
                "If a guest disconnects, everyone else keeps playing instead of going back to the menu. (If the host leaves, the game still ends.)");
            ColourCursors = Config.Bind("General", "ColourCursors", true,
                "Give each player's cursor its own colour.");
            FixCartBaskets = Config.Bind("General", "FixCartBaskets", true,
                "Host: on the cart level, put eggs back on the order if a player without the mod wrongly removes them. Stops eggs falling through the cart.");

            QuietGameLogs = Config.Bind("Performance", "QuietGameLogs", true,
                "Skip the game's routine debug messages. The game writes one every time an item is grabbed, which causes small stutters with more players. Warnings and errors are still logged.");
            HitchLog = Config.Bind("Performance", "HitchLog", false,
                "Troubleshooting: record every frame slower than 50 ms to BepInEx/MorePlayers-hitches.log.");

            // BepInEx loads plugins before Unity has finished starting up, and touching some game code that
            // early crashes this game. Wait for the first scene before patching anything.
            SceneManager.sceneLoaded += OnFirstScene;
        }

        static bool s_started;

        static void OnFirstScene(Scene scene, LoadSceneMode mode)
        {
            if (s_started) return;
            s_started = true;
            SceneManager.sceneLoaded -= OnFirstScene;

            var harmony = new Harmony(GUID);
            int ok = 0, failed = 0;
            foreach (var t in typeof(Plugin).Assembly.GetTypes())
            {
                if (t.GetCustomAttributes(typeof(HarmonyPatch), false).Length == 0) continue;
                try { harmony.CreateClassProcessor(t).Patch(); ok++; }
                catch (Exception e) { failed++; Log.LogError($"Could not apply {t.Name}. The game may have updated. {e}"); }
            }

            if (QuietGameLogs.Value)
            {
                // Drops plain Debug.Log calls before Unity captures a stack trace or writes the log file.
                Debug.unityLogger.filterLogType = LogType.Warning;
                Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            }

            var go = new GameObject("MorePlayersRunner") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<Runner>();

            if (failed == 0) Log.LogInfo($"{NAME} {VERSION} ready. Lobbies you host allow {MaxPlayers.Value} players.");
            else Log.LogWarning($"{NAME} {VERSION}: {ok} patches applied, {failed} failed. Some features won't work.");
        }
    }
}
