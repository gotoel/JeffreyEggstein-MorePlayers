# More Players for Jeffrey Eggstein

Play **Jeffrey Eggstein** with **4 friends or more** instead of just 2.

[**⬇ Download the latest version**](https://github.com/gotoel/JeffreyEggstein-MorePlayers/releases/latest)

---

## Install (2 minutes)

1. **Download** `JeffreyEggstein-MorePlayers-vX.X.X.zip` from the [latest release](https://github.com/gotoel/JeffreyEggstein-MorePlayers/releases/latest).
   *(Ignore the one that says `plugin-only` unless you already use other mods.)*
2. In **Steam**, right-click **Jeffrey Eggstein** → **Manage** → **Browse local files**.
3. **Extract everything** from the zip into that folder (the one with `Jeffrey Eggstein.exe` in it).
4. **Play** the game like normal. The first launch takes a few extra seconds.

That's it. To check it worked, open `BepInEx\LogOutput.log` in the game folder and look for **"More Players ... ready"**.

---

## Who needs to install it?

| | Host | Friends joining |
|---|:---:|:---:|
| Let more than 2 people join | ✅ needed | not needed |
| Eggs on the cart level don't fall through | ✅ needed | not needed |
| Held eggs show in the right place | ✅ | ✅ needed |
| Each player gets their own flashlight and cursor colour | ✅ | ✅ needed |
| Someone leaving doesn't kick everyone to the menu | ✅ | ✅ needed |

**Short version:** only the host *has* to have it, but **everyone should install it**. Friends without the mod can still join, but they'll see some glitches, like eggs floating in mid-air when 3+ people are grabbing things.

---

## How to play with more people

1. **Host** a game like you normally would.
2. Invite a friend in the Steam window that pops up.
3. **Press `F6`** to open the invite window again and invite the next friend. Repeat for each person.

---

## Settings

After you've launched the game once with the mod, open this file in Notepad:

`BepInEx\config\eggstein.moreplayers.cfg`

| Setting | Default | What it does |
|---|---|---|
| `MaxPlayers` | `4` | How many people can join your lobby (2–16). Only the host's setting counts. |
| `InviteKey` | `F6` | Key that reopens the Steam invite window. |
| `KeepPlayingWhenGuestLeaves` | `true` | If a friend disconnects, everyone else keeps playing. |
| `ColourCursors` | `true` | Each player's cursor gets its own colour. |
| `FixCartBaskets` | `true` | Host: stops eggs falling through the carts on the cart level. |
| `QuietGameLogs` | `true` | Turns off the game's debug messages, which cause small stutters with more players. |
| `HitchLog` | `false` | Troubleshooting only: records stutters to `BepInEx\MorePlayers-hitches.log`. |

---

## Uninstall

Delete these from the game folder:

- `BepInEx` (folder)
- `winhttp.dll`
- `doorstop_config.ini`
- `.doorstop_version`

To just turn the mod off for a while, delete `BepInEx\plugins\EggsteinMorePlayers`.

---

## Good to know

- **The game is balanced for 2.** With 4 people, some levels get a lot easier.
- **If the host leaves, the game ends for everyone.** That's how the game works and the mod can't change it.
- **Game updates can break the mod.** Jeffrey Eggstein is in Early Access and changes often. If the game updates and the mod stops working, check here for a new version.
- **Stuttering at the start of a level?** That's usually your graphics card preparing new effects, not the mod. If it bothers you, try the Steam launch option `-force-d3d11`.

---

## Problems?

[Open an issue](https://github.com/gotoel/JeffreyEggstein-MorePlayers/issues) and attach `BepInEx\LogOutput.log` from your game folder. It helps to mention:

- whether you were the host or a guest
- how many players there were
- which level it happened on
- whether everyone had the mod

---

## For developers

How it works, how to build it, and how to check it after a game update: [docs/DEVELOPING.md](docs/DEVELOPING.md).

---

*Fan-made mod. Not made by or affiliated with Grabba Guild Games. Uses [BepInEx](https://github.com/BepInEx/BepInEx). Licensed under [MIT](LICENSE).*
