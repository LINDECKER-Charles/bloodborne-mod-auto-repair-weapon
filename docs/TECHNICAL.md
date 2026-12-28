# Technical sheet — Repair Tool

**English** · [Français](TECHNICAL.fr.md) · [← Back to the README](../README.md)

## At a glance

| Spec | Detail |
|---|---|
| **Game** | Bloodborne (PS4), CUSA03173 — patch 1.09 |
| **Runs on** | bbport (confirmed in game), shadPS4 (same game files, not tested in game yet) — Windows |
| **Item** | Repair Powder (French game: Poudre de réparation), goods 1340, hunter tool, 3000 echoes at the Bath Messengers |
| **Effect** | by default the mod's own effect 7210092, a clone of the game's unused « Weapon Repair » (3969): repairs the right-hand weapon in hand; with `repair: "both"`, the game's effect 1330, which repairs both right-hand weapons; plus a 2-second halo |
| **Cost** | 4 to 6 Quicksilver Bullets per use, 6 by default (`bulletCost`) |
| **Files replaced** | `param/gameparam/gameparam.parambnd.dcx`, `event/common.emevd.dcx`, `msg/<language>/item.msgbnd.dcx` for each language (22 in patch 1.09); with an icon (the default), also `menu/menu_knowledge_00184.tpf.dcx` and `menu/common.tpf.dcx`: 26 files, 24 with `icon: null` |
| **Tool** | `bb-repair-tool`, self-contained Windows x64 executable, offline, built with .NET 10 |
| **Downloads** | each GitHub release: the tool and two ready-to-use files for patch 1.09 (the weapon in hand, or both right-hand weapons); [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/858): the ready-to-use files only (the main one, and the alternative as an optional file) |
| **Shipped game files** | none in the repository nor in the tool's archive (which ships one icon image from Dark Souls III, `config/repair-powder.png`); only the ready-to-use files (GitHub releases, Nexus Mods) carry modified game files, and no executable |

**Contents** — [How it works](#how-it-works) · [Requirements](#requirements) · [Install](#install) ·
[Command line](#command-line) · [Configuration](#configuration) · [Compatibility](#compatibility) ·
[Test in game](#test-in-game) · [Development](#development) · [Credits](#credits) · [Legal](#legal)

## How it works

The tool adds one item to the game and the event that gives it its effect. Everything is cloned from rows and events
the game already has; no existing row is edited.

| What | ID | Built from | Changed |
|---|---:|---|---|
| Item (`EquipParamGoods`) | 1340 | 1310, Empty Phantasm Shell | the paper animation and bullet cost are kept; its effect points to the marker (7210091) instead of an enchantment; no use-limit categories, so any weapon accepts it, elemental gems included; no stat requirement; not a hunter tool of the trophy; icon if you give an image; `bulletConsumeNum` from the settings |
| Halo (`SpEffectParam`) | 7210090 | 1080, a weapon buff of the papers' family | lasts 2 seconds, without its magic damage bonus; being a weapon buff, it replaces the effect of an active paper |
| Marker (`SpEffectParam`) | 7210091 | 13101, a neutral effect on self | no category, lasts 1 second: it replaces nothing on the player |
| Repair (`SpEffectParam`), `repair: "held"` only | 7210092 | 3969, « Weapon Repair », unused in the game | effect type `stateInfo` 26 (Demon's Souls' grindstone type), `wepParamChange` 1 (right-hand weapon); only `insideDurability` is set, to −150, the value of 1330. Verified in game: only the weapon in hand is repaired |
| Shop rows (`ShopLineupParam`) | 100018, 110018, 120018, 130018, 140018 | the Pebble row of each lineup (x0003), always on sale | item 1340, price 3000, unlimited stock, no unlock flag |
| Event (`common.emevd`) | 72100900 | — | started by event 0 |
| Texts (`item.msgbnd`, every language) | 1340 | — | name, short description and caption: French for the French game, English for every other language; they say which weapons are repaired, per `repair` |

The Bath Messengers' script opens one of five 10000-row lineups, picked by the game's progress: the tool has a row in
each, so it is always available.

**The event.** Using the tool puts the marker on the player. Event 72100900 (appended to the game's event 0, which runs
at each map load) waits for the marker, gives the repair effect and the halo, waits for the marker to end, then starts
over. The repair effect is the mod's own 7210092 (the weapon in hand) by default, or, with `repair: "both"`, the game's
1330 « Weapon and Armor Repair » (`insideDurability` −150, `stateInfo` 146), with no row of its own: that build is
byte-identical to the 1.0.1 ready-to-use file, item texts included. The patcher refuses a `common.emevd` whose event 0
can end before the line it appends, or that already holds the event.

**The icon.** The shipped settings name `repair-powder.png`, Dark Souls III's Repair Powder icon: that is the default. With
`icon: null` the item keeps the Empty Phantasm Shell's, its template's. With a PNG (`icon`), the tool draws it, in BC7
with PS4 tiling, into two places: the picture used by the item's details and the quick item slot
(`menu/menu_knowledge_00184.tpf.dcx`, a game icon that no item uses), and cell 184 of the small-icon atlas
`menu/common.tpf.dcx`, used by the inventory and shop lists. It refuses to draw into a cell that already holds an
icon.

**Safeguards.** Every ID the mod adds must be free in the base files, otherwise the build stops (another mod, or a
file this tool already built). No game byte goes into the repository: the tool reads your files and writes the mod
where the target loads it.

```mermaid
flowchart LR
    game["Your game<br/>(CUSA03173)"] --> bb["bbport: what it loaded<br/>last_run.log: generated layers,<br/>&lt;game&gt;-mods, enabled mods"]
    game --> sh["shadPS4: what it loads<br/>game, update, &lt;game&gt;-mods"]
    bb --> patch["Clone rows, event, texts,<br/>icon"]
    sh --> patch
    patch --> bbmod["bbport<br/>mods\RepairTool<br/>+ repair-tool.json"]
    patch --> shmod["shadPS4<br/>&lt;game&gt;-mods\dvdroot_ps4<br/>+ .repair-tool\repair-tool.json"]
```

## Requirements

- **bbport** or **shadPS4** (Windows), playing Bloodborne CUSA03173 at patch 1.09. Under bbport, **launch the game once**
  before the first install: the tool reads bbport's `last_run.log`.
- Tool: your own dump of Bloodborne (the folder holding `eboot.bin` and `dvdroot_ps4`), and Windows for the release.
  Other systems: build from source (see [Development](#development)).
- **One target per game.** bbport also loads `<game>-mods`: installing for shadPS4 on the game bbport plays makes the
  mod active in bbport too, and `install bbport` / `plan bbport` then refuse while that shadPS4 install is there (the
  tool would be added twice).
- **Tested in game: bbport only** (purchase, repair, icon). shadPS4 reads the same game files, but the tool has not
  been tested in game under shadPS4 yet: reports are welcome
  ([issues](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/issues/new?template=bug_report.yml)).

## Install

### With the tool

1. Download `bb-repair-tool-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) and
   extract it anywhere — **not** into bbport's `mods` folder. It holds `bb-repair-tool/`: `bb-repair-tool.exe`,
   `config/repair-tool.json`, `local.settings.example.json`, `LICENSE`, `README.txt`, and three scripts per target:
   `install-bbport.cmd`, `uninstall-bbport.cmd`, `plan-bbport.cmd`, `install-shadps4.cmd`, `uninstall-shadps4.cmd`
   and `plan-shadps4.cmd`.
2. Double-click the install script of your target.
   - **bbport**: `install-bbport.cmd` installs into `<bbport>\mods\RepairTool`, with a manifest, `repair-tool.json`.
   - **shadPS4**: `install-shadps4.cmd` installs into `<game>-mods\dvdroot_ps4\...` (see
     [shadPS4's overlay](#shadps4s-overlay)), with its record in `<game>-mods\.repair-tool\repair-tool.json`.
3. Restart the game. bbport enables a new mod folder by itself (launcher page "Mods & patches"); put **RepairTool
   last** if you use other mods. shadPS4 needs nothing more.

The `.cmd` files accept a folder dropped onto them: for bbport, its folder (the one holding `Bloodborne.exe`); for
shadPS4, the game folder it runs (the one holding `eboot.bin`). Run the install again after you add or change another
mod, or edit `config/repair-tool.json`.

**Finding bbport.** The folder comes from the first of: `--bbport`, `bbportDir` of `local.settings.json` (copy
`local.settings.example.json`, beside the executable), then detection — the folder bbport's launcher plays from is
looked for above and beside its `game_dir` (`%APPDATA%\bbport-launcher\settings.json`; only its path keys are read),
then above the tool (release extracted inside bbport). A bbport folder holds `Bloodborne.exe` and `scripts\mods.py`.
None found, or several: the tool stops and asks for the folder.

**Finding the game (bbport).** The dump to read: `--game`, else `gameDir` of `local.settings.json`, else the game of
bbport's launcher, else `<bbport>\rom`.

**Finding the game (shadPS4).** The game folder shadPS4 runs, the one holding `eboot.bin`: `--game`, else
`shadps4GameDir` of `local.settings.json`, else the game found among shadPS4's game folders (`General.install_dirs` of
`%APPDATA%\shadPS4\config.json`). It is never deduced from bbport's launcher or from `gameDir`. None found, or several:
the tool stops and says where it looked. A portable shadPS4 (`user` beside its executable) or an older one (settings
in `config.toml`) is not read: pass the folder instead.

#### shadPS4's overlay

shadPS4 reads every game file from `<game>-mods` first, then `<game>-UPDATE` (or `-patch`), then the game. That folder
is **one overlay shared by every mod**, so the tool writes into it file by file instead of owning a folder:

- **Built on what shadPS4 loads**: game < update < other mods' files already in `-mods`. When another mod's file is
  there, the tool builds on top of it (they stack), keeps a copy in `<game>-mods\.repair-tool\base` and puts it back
  on uninstall.
- **Record**: `<game>-mods\.repair-tool\repair-tool.json`, with the hash of each file written. If a file the tool wrote
  was replaced since (by another mod), `install` and `uninstall` refuse and change nothing.
- **Uninstall** removes only the tool's files, restores the kept copies and removes the folders left empty.
- **No ordering**: shadPS4 has no "Mods & patches" page, nothing to put last. Run the install again after adding or
  changing another mod.

> The console messages are in French. Windows may warn about an unknown publisher: the executable is not code-signed.
> It is built from this repository by GitHub Actions, and it never connects to the internet. To check that a download
> is that build: [Verify a release](../SECURITY.md#verify-a-release).

### Ready to use

Two files, `bb-repair-tool-<version>-ready-1.09.zip` (repairs the weapon in hand) and
`bb-repair-tool-<version>-ready-both-1.09.zip` (repairs both right-hand weapons), are on each GitHub release, next to
the tool, and are the only files of the Nexus Mods page (the first as the main file, the second as an optional file):
Nexus's antivirus scan held the tool's executable in quarantine for another mod of the same author, so the tool is on
GitHub only. Install **only one** of them: both extract to the same `mods\RepairTool` folder (bbport) or the same
`<game>-mods` files (shadPS4), so the second replaces the first. They replace the same 26 game files and differ by the
item's texts, the event and the repair effect (see [How it works](#how-it-works)); each archive has 28 entries: the 26
files, `repair-tool.json` and `README.txt`. The archive holds one folder, `RepairTool`, and no executable: `dvdroot_ps4/...` (26 game files:
`param/gameparam/gameparam.parambnd.dcx`, `event/common.emevd.dcx`, `msg/<language>/item.msgbnd.dcx` for 22
languages, and the 2 menu files `menu/menu_knowledge_00184.tpf.dcx` and `menu/common.tpf.dcx`), `repair-tool.json` (the tool's manifest, with no local path) and a README. It is built from patch 1.09
alone, with the settings as shipped (6 bullets, Repair Powder icon; `repair` is `"held"`, or `"both"` for the second
file), on the maintainer's PC by `release/ready.ps1`.

- **bbport**: extract it into bbport's `mods` folder so that you get `mods\RepairTool\dvdroot_ps4`. The tool
  recognises the manifest, so `install bbport` replaces this folder and `uninstall bbport` removes it.
- **shadPS4**: copy `RepairTool\dvdroot_ps4` into `<game>-mods` so that you get `<game>-mods\dvdroot_ps4`, the folder
  next to the game folder (for a game in `D:\Games\CUSA03173`: `D:\Games\CUSA03173-mods`), **and** copy
  `RepairTool\repair-tool.json` into `<game>-mods\.repair-tool\` (create that folder). With that manifest the tool
  treats the files as its own shadPS4 install: `plan shadps4` reports it as installed and to be replaced, `install
  shadps4` replaces it, and `uninstall shadps4` removes its 26 files, the `.repair-tool` folder and the folders left
  empty, and leaves other mods' files alone. Verified on a scratch game.

Restart the game. It replaces the files above as a whole: it cannot be combined with another mod that replaces the
same ones (for example Auto-refill from Storage's ready-to-use file, which replaces `gameparam`; or a menu icon mod, since it replaces `menu/common.tpf.dcx`). Take the tool in that
case: it stacks. Under shadPS4 the copy overwrites another mod's same files in `-mods`: they are lost, not kept. With
other mods, use the tool, which builds on top of them and puts them back on uninstall. Without the tool, delete the
copied files and `<game>-mods\.repair-tool`. One target per game: bbport also loads shadPS4's `<game>-mods`.

### Uninstall

1. **Sell or throw away every Repair Powder**, carried and in storage: without the mod, the game no longer knows the
   item.
2. Double-click the uninstall script of your target.
   - **bbport**: `uninstall-bbport.cmd` deletes `mods\RepairTool`, and only if the folder holds the tool's manifest
     (anything else stops it without deleting). For the ready-to-use file, deleting the folder does the same.
   - **shadPS4**: `uninstall-shadps4.cmd` removes the tool's files from `<game>-mods` (see
     [shadPS4's overlay](#shadps4s-overlay)). It does the same for the ready-to-use file copied with its manifest;
     without the tool, delete the copied files and `<game>-mods\.repair-tool`.
3. Restart the game.

Saves are not touched by the tool.

## Command line

The `.cmd` files are shortcuts for `bb-repair-tool.exe`:

```sh
bb-repair-tool plan      <bbport|shadps4> [--bbport <dir>] [--game <dir>] [--config <file>]   # settings, folders found, layers, base of each file
bb-repair-tool install   <bbport|shadps4> [--bbport <dir>] [--game <dir>] [--config <file>]   # build, then install: mods\RepairTool or <game>-mods
bb-repair-tool uninstall <bbport|shadps4> [--bbport <dir>] [--game <dir>]
bb-repair-tool build     --game <dir> --out <dir> [--config <file>]                          # build from the game alone (no other layer) into <out>\RepairTool
bb-repair-tool --version
```

- `--bbport`: bbport's folder (see [Finding bbport](#with-the-tool)). bbport only: an error with `shadps4`.
- `--game`: for bbport, the dump to read; for shadPS4, the game folder it runs (the one holding `eboot.bin`). Defaults
  in [Finding the game](#with-the-tool).
- `--config`: the settings file; by default `config\repair-tool.json` beside the executable. Without the file, the
  default settings apply.
- `plan` prints the settings, the folders found, the layers in load order, and for each file the mod would write, the
  layer it is built on. Under bbport it also lists the layers of the last start whose folder is gone; under shadPS4 it
  says whether the tool is installed. Nothing is written.
- `install bbport` warns when a layer loaded after RepairTool replaces one of its files. `install shadps4` warns when
  it builds on another mod's file, and when bbport plays the same game (it loads `<game>-mods` too).
- `build` is for a build outside bbport and shadPS4 (the ready-to-use file is made this way).

## Configuration

Edit [`config/repair-tool.json`](../config/repair-tool.json) (comments allowed), then run the install again. The tool
reads it when it builds the mod; the game never does. Without the file, or without a key, the default applies.

```json
{
  "bulletCost": 6,
  "repair": "held",
  "icon": "repair-powder.png"
}
```

- **`bulletCost`**: Quicksilver Bullets consumed per use, an integer from 4 to 6 (default 6). Anything else stops the
  build with an error. The cost also appears in the item's texts.
- **`repair`**: the weapons one use repairs. `"held"` (default): the right-hand weapon in your hand. `"both"`: both
  right-hand weapons, as in 1.0.1. The item's texts say which. Run the install again (`install-bbport.cmd` /
  `install-shadps4.cmd`) after changing it.
- **`icon`**: a PNG image, path relative to the settings file; `null` or absent keeps the Empty Phantasm Shell's icon.
  The release ships `config/repair-powder.png` (Dark Souls III's Repair Powder), and the shipped file names it: replace
  that file or point `icon` to another PNG. If the file `icon` names is missing, the tool warns and keeps the shell's
  icon. The image is framed and fitted into the game's icon
  sizes.
- **Errors**: broken JSON, or a value out of range, stop the build; the defaults never silently replace a file you
  wrote.

### `local.settings.json`

Beside the executable (from a clone: beside the built one, in `bin`), optional, per machine; copy
`local.settings.example.json`:

| Key | Role |
|---|---|
| `bbportDir` | bbport's folder, instead of the detection |
| `gameDir` | bbport: the game to read, instead of the launcher's |
| `shadps4GameDir` | shadPS4: the game folder it runs (holds `eboot.bin`), instead of the detection |

## Compatibility

- **Stacking, bbport.** The tool builds on top of what bbport loaded at its last start (`last_run.log`): the game,
  bbport's generated layers, `<game>-mods`, then the enabled mods in their order. Another mod that changes `gameparam`,
  the common events or the item texts is therefore kept. Two conditions: **RepairTool loads last** in "Mods & patches"
  (the tool warns otherwise), and you **run the install again** after adding or changing another mod.
- **Stacking, shadPS4.** The tool builds on what shadPS4 loads: the game, its update, then the files other mods already
  put in `<game>-mods` (kept and put back on uninstall, see [shadPS4's overlay](#shadps4s-overlay)). **Run the install
  again** after adding or changing another mod. A file of the tool replaced since by another mod makes `install` and
  `uninstall` refuse, without changing anything.
- **bbport and shadPS4 on one game.** bbport loads `<game>-mods` too. A mod installed for shadPS4 on the game bbport
  plays is therefore active in bbport as well (the tool warns, and only `uninstall shadps4` removes it), and
  `install bbport` / `plan bbport` refuse while it is there. Pick one target per game.
- **Layers gone.** A layer of bbport's last start whose folder no longer exists is skipped, with a warning.
- **A folder in the way.** If `mods\RepairTool` exists without the tool's manifest, the install stops: rename it first.
- **Ready-to-use file.** Whole-file replacement: no stacking with a mod that replaces the same files (see
  [Install](#ready-to-use)).
- **Online.** Only local game files change, nothing is sent to the server. No executable patch: bbport disables those
  online, not file mods, so online play is kept under bbport. Nothing is claimed for shadPS4.
- **Saves.** Not touched by the tool. Remove the Repair Powder before uninstalling.

## Test in game

1. Start the game under bbport or shadPS4, go to the Hunter's Dream and check the Bath Messengers' list: **Repair
   Powder** (Poudre de réparation in French) for 3000 echoes. Buy it, and put it in a quick item slot.
2. Take a worn right-hand weapon (two, for `repair: "both"`), and keep at least 6 Quicksilver Bullets (or your configured cost).
3. Use the tool.
4. Expected: a halo of about 2 seconds on the weapon, durability restored on the weapon in your hand (and only that
   one; with `repair: "both"`, on **both** right-hand weapons), and the bullets reduced by the configured cost.

Done on bbport (purchase, repair, icon). Not done yet on shadPS4: if you run it there, please report the result.

## Development

Requires the .NET 10 SDK or newer, and the formats submodule: clone with `--recurse-submodules` (or
`git submodule update --init`).

```sh
dotnet build BloodborneRepairTool.slnx   # warnings are errors
dotnet test BloodborneRepairTool.slnx    # tests on game files are skipped without BB_GAME_DIR
dotnet run --project src/RepairTool -- plan bbport --bbport <bbport>
dotnet run --project src/RepairTool -- plan shadps4 --game <game>
```

To run the tests against your own dump: `BB_GAME_DIR=<game folder> dotnet test BloodborneRepairTool.slnx`.

| Folder | Content |
|---|---|
| `lib/bloodborne-formats` | Submodule ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): reading and writing the game's formats. A format change is made there, with its byte-exact test on the game's files. |
| `src/RepairTool` | The tool (`bb-repair-tool`): patching, bbport and shadPS4 layering, deployment, command line. |
| `tests/RepairTool.Tests` | Unit tests. |
| `config/` | The settings file shipped with the tool. |
| `release/` | Release packaging, the files shipped next to the executable, the ready-to-use build (`ready.ps1`, `ready/`), and the Nexus Mods publisher (`nexus/`, `nexus.json`). |
| `docs/` | This sheet, illustrations, Nexus Mods page. |

A new `<Version>` in `Directory.Build.props` reaching `main` is published by CI as a GitHub release (the tool, its
SHA-256 and its attestation). The maintainer then builds, on their PC (CI has no game files), the ready-to-use file for
patch 1.09 with `release/ready.ps1 -Upload` (both files), which adds them to that release and starts the `Nexus Mods`
workflow: it sends those same files to Nexus Mods. See [CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Credits

Thanks to the FromSoftware modding community, whose tools and documentation (Smithbox, WitchyBND, DarkScript3,
Paramdex) map these formats. The tool reads the param definitions shipped with the game itself (PARAMDEF) and depends
on no third-party modding library.

Repair Powder icon from Dark Souls III © FromSoftware / Bandai Namco Entertainment, via the Dark Souls Wiki (Fandom); not covered by the MIT license. Source: <https://static.wikia.nocookie.net/darksouls/images/0/0e/Repair_Powder_%28DSIII%29.png>.

## Legal

Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment. Bloodborne
is a trademark of Sony Interactive Entertainment. This repository and the tool's archive contain **no game file**:
the tool generates the mod on your machine from your own copy of the game; they do contain one image of another
FromSoftware game, the Repair Powder icon (see Credits). The ready-to-use files, on the GitHub releases and on Nexus
Mods, are the mod ready-built for patch 1.09: modified FromSoftware files. The files you generate (`out/`, `*.dcx`)
contain FromSoftware data — do not redistribute them.

Code under the [MIT license](../LICENSE). The illustrations in `docs/images` show game imagery © FromSoftware / Sony
Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne Legendary Run logo belongs to its project:
neither is covered by the MIT license (see [docs/images/CREDITS.md](images/CREDITS.md)).
