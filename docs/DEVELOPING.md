# Developing More Players

## How it works

The mod is a [BepInEx 5](https://github.com/BepInEx/BepInEx) plugin. It uses [Harmony](https://github.com/BepInEx/HarmonyX) to change a handful of the game's methods while the game runs. It never modifies any game files.

The game was written for exactly two players. Its code keeps a single "other player" cursor (`Photon_MultiplayerCursor.otherPlayersMPCursor`), so with 3+ players things get attached to the wrong person. The patches:

| File | What it fixes |
|---|---|
| `Patches/LobbyPatches.cs` | Raises the lobby size (host). Remembers the host. Lists every joined player's name. A guest leaving no longer ends the game. |
| `Patches/GrabbingPatches.cs` | Tracks every player's cursor. Held items follow the cursor of whoever grabbed them. |
| `Patches/LookCameraPatches.cs` | Look-around scenes: anyone can steer, everyone's input is added up, one flashlight per player. |
| `Patches/CartBasketPatches.cs` | Level 3 carts: the host puts back eggs that unmodded players wrongly remove from the order. |
| `Cursors.cs` | The list of everyone's cursors, plus cursor colours. |
| `Runner.cs` | The F6 invite key and the optional hitch log. |

Patching waits until the first scene loads. Patching this game's code during BepInEx's early startup crashes it.

## Building

You need the [.NET SDK](https://dotnet.microsoft.com/download) (8 or newer).

```sh
dotnet build src/MorePlayers -c Release
```

The result is `src/MorePlayers/bin/Release/EggsteinMorePlayers.dll`. Copy it to `BepInEx/plugins/EggsteinMorePlayers/` in your game folder.

### Why there are "stubs"

The game's own DLLs can't be put on GitHub, so the mod compiles against **reference stubs** in `src/Stubs`. These are empty declarations that only name the classes and fields the mod uses. They're never shipped. At runtime the mod binds to the real game DLLs by name.

To build against your real game instead:

```sh
dotnet build src/MorePlayers -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\Jeffrey Eggstein"
```

## After a game update: check the mod still fits

```sh
dotnet build src/MorePlayers -c Release
dotnet run --project tools/ApiCheck -- src/MorePlayers/bin/Release/EggsteinMorePlayers.dll "D:\SteamLibrary\steamapps\common\Jeffrey Eggstein"
```

It checks every class, field and method the mod uses, plus every method it patches, against your installed game. Anything that was renamed, removed or changed type is listed as `MISSING`. Fix those in `src/Stubs` and the patches, then test in-game.

## Using something new from the game

1. Add the field or method to the right stub in `src/Stubs` with **exactly** the game's name and type. Use a decompiler such as [ILSpy](https://github.com/icsharpcode/ILSpy) or [dnSpy](https://github.com/dnSpyEx/dnSpy) on your own copy of the game.
2. Use it in the mod.
3. Run ApiCheck to confirm it matches.

Don't copy game code into this repo, only names and types.

## Releasing

1. Bump `VERSION` in `src/MorePlayers/Plugin.cs`.
2. Add a section for it at the top of `CHANGELOG.md`, like `## [1.2.0] - 2026-12-20`.
3. Commit, then tag and push:
   ```sh
   git tag v1.2.0
   git push origin main v1.2.0
   ```

GitHub Actions builds the mod and publishes a release with both zips. The tag has to match `VERSION` or the build stops. Every normal push also builds a test copy, which you can download from that run's page under **Actions**.

## Testing checklist

There are no automated in-game tests, so before a release, play a session with 3+ people and check:

- [ ] Lobby accepts more than 2 players and F6 reopens the invite window
- [ ] Held eggs follow the right person on every screen
- [ ] Look-around scenes: everyone can steer, everyone has a flashlight
- [ ] Level 3: eggs stay in the cart when the order is submitted
- [ ] A guest leaving mid-level doesn't end the game for everyone else
- [ ] `BepInEx/LogOutput.log` says `ready` and shows no errors
