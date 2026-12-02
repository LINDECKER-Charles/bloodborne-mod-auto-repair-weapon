# Technical sheet — Repair Tool

**English** · [Français](TECHNICAL.fr.md) · [← Back to the README](../README.md)

## At a glance

| Spec | Detail |
|---|---|
| **Game** | Bloodborne (PS4), CUSA03173 — patch 1.09 |
| **Runs on** | bbport only (Windows), never shadPS4 |
| **Item** | Repair Powder (French game: Poudre de réparation), goods 1340, hunter tool, 3000 echoes at the Bath Messengers |
| **Effect** | game effect 1330 (repairs both right-hand weapons) + a 2-second halo |
| **Cost** | 4 to 6 Quicksilver Bullets per use, 6 by default (`bulletCost`) |
| **Files replaced** | `param/gameparam/gameparam.parambnd.dcx`, `event/common.emevd.dcx`, `msg/<language>/item.msgbnd.dcx` for each language (22 in patch 1.09); with a custom icon, also `menu/menu_knowledge_00184.tpf.dcx` and `menu/common.tpf.dcx` |
| **Tool** | `bb-repair-tool`, self-contained Windows x64 executable, offline, built with .NET 10 |
| **Downloads** | the tool (GitHub release, Nexus Mods), and a ready-to-use file for patch 1.09 (Nexus Mods, to be published) |
| **Shipped game files** | none on GitHub; only the ready-to-use file on Nexus Mods carries modified ones |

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
| Shop rows (`ShopLineupParam`) | 100018, 110018, 120018, 130018, 140018 | the Pebble row of each lineup (x0003), always on sale | item 1340, price 3000, unlimited stock, no unlock flag |
| Event (`common.emevd`) | 72100900 | — | started by event 0 |
| Texts (`item.msgbnd`, every language) | 1340 | — | name, short description and caption: French for the French game, English for every other language |

The Bath Messengers' script opens one of five 10000-row lineups, picked by the game's progress: the tool has a row in
each, so it is always available.

**The event.** Using the tool puts the marker on the player. Event 72100900 (appended to the game's event 0, which
runs at each map load) waits for the marker, gives effect 1330 (the game's repair of both right-hand weapons) and the
halo, waits for the marker to end, then starts over. The patcher refuses a `common.emevd` whose event 0 can end before
the line it appends, or that already holds the event.

**The icon.** By default the item uses the Empty Phantasm Shell's. With a PNG (`icon`), the tool draws it, in BC7
with PS4 tiling, into two places: the picture used by the item's details and the quick item slot
(`menu/menu_knowledge_00184.tpf.dcx`, a game icon that no item uses), and cell 184 of the small-icon atlas
`menu/common.tpf.dcx`, used by the inventory and shop lists. It refuses to draw into a cell that already holds an
icon.

**Safeguards.** Every ID the mod adds must be free in the base files, otherwise the build stops (another mod, or a
file this tool already built). No game byte goes into the repository: the tool reads your files and writes the mod
next to bbport.

```mermaid
flowchart LR
    game["Your game<br/>(CUSA03173)"] --> layers["What bbport loaded<br/>last_run.log: generated layers,<br/>&lt;game&gt;-mods, enabled mods"]
    layers --> patch["Clone rows, event, texts,<br/>icon"]
    patch --> mod["mods\RepairTool<br/>+ repair-tool.json"]
```

## Requirements

- **bbport** (Windows), playing Bloodborne CUSA03173 at patch 1.09. **Launch the game once under bbport** before the
  first install: the tool reads bbport's `last_run.log`.
- Tool: your own dump of Bloodborne (the folder holding `eboot.bin` and `dvdroot_ps4`), and Windows for the release.
  Other systems: build from source (see [Development](#development)).

## Install

### With the tool

1. Download `bb-repair-tool-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) and
   extract it anywhere — **not** into bbport's `mods` folder. It holds `bb-repair-tool/`: `bb-repair-tool.exe`,
   `config/repair-tool.json`, `local.settings.example.json`, `LICENSE`, `README.txt`, `install-bbport.cmd`,
   `uninstall-bbport.cmd` and `plan.cmd`.
2. Double-click `install-bbport.cmd`. The tool installs into `<bbport>\mods\RepairTool`, with a manifest,
   `repair-tool.json`.
3. Restart the game. bbport enables a new mod folder by itself (launcher page "Mods & patches"); put **RepairTool
   last** if you use other mods.

The `.cmd` files accept a bbport folder dropped onto them. Run the install again after you add or change another mod,
or edit `config/repair-tool.json`.

**Finding bbport.** The folder comes from the first of: `--bbport`, `bbportDir` of `local.settings.json` (copy
`local.settings.example.json`, beside the executable), then detection — the folder bbport's launcher plays from is
looked for above and beside its `game_dir` (`%APPDATA%\bbport-launcher\settings.json`; only its path keys are read),
then above the tool (release extracted inside bbport). A bbport folder holds `Bloodborne.exe` and `scripts\mods.py`.
None found, or several: the tool stops and asks for the folder.

**Finding the game.** `--game`, else `gameDir` of `local.settings.json`, else the game of bbport's launcher, else
`<bbport>\rom`.

> The console messages are in French. Windows may warn about an unknown publisher: the executable is not code-signed.
> It is built from this repository by GitHub Actions, and it never connects to the internet. To check that a download
> is that build: [Verify a release](../SECURITY.md#verify-a-release).

### Ready to use (Nexus Mods)

The file `bb-repair-tool-<version>-ready-1.09.zip` holds one folder, `RepairTool`: `dvdroot_ps4/...` (the mod as
bbport loads it), `repair-tool.json` (the tool's manifest) and a README. It is built from patch 1.09 alone, with the
default settings (6 bullets, default icon), on the maintainer's PC by `release/ready.ps1`.

Extract it into bbport's `mods` folder so that you get `mods\RepairTool\dvdroot_ps4`, and restart the game. It
replaces the files above as a whole: it cannot be combined with another mod that replaces the same ones (for example
Auto-refill from Storage's ready-to-use file, which replaces `gameparam`). Take the tool in that case: it stacks. The
tool recognises the manifest, so `install` replaces this folder and `uninstall` removes it.

### Uninstall

1. **Sell or throw away every Repair Powder**, carried and in storage: without the mod, the game no longer knows the
   item.
2. Double-click `uninstall-bbport.cmd`: it deletes `mods\RepairTool`, and only if the folder holds the tool's manifest
   (anything else stops it without deleting). For the ready-to-use file, deleting the folder does the same.
3. Restart the game.

Saves are not touched by the tool.

## Command line

The `.cmd` files are shortcuts for `bb-repair-tool.exe`:

```sh
bb-repair-tool plan      [--bbport <dir>] [--game <dir>] [--config <file>]   # settings, layers of the last start, base of each file
bb-repair-tool install   [--bbport <dir>] [--game <dir>] [--config <file>]   # build, then install into mods\RepairTool
bb-repair-tool uninstall [--bbport <dir>] [--game <dir>]
bb-repair-tool build     --game <dir> --out <dir> [--config <file>]          # build from the game alone (no bbport layers) into <out>\RepairTool
bb-repair-tool --version
```

- `--bbport`: bbport's folder (see [Finding bbport](#with-the-tool)).
- `--game`: the game to read; by default the one of `local.settings.json`, then of bbport's launcher, then
  `<bbport>\rom`.
- `--config`: the settings file; by default `config\repair-tool.json` beside the executable. Without the file, the
  default settings apply.
- `plan` prints the settings, the layers of bbport's last start in load order, the layers whose folder is gone, and for
  each file the mod would write, the layer it is built on. Nothing is written.
- `install` warns when a layer loaded after RepairTool replaces one of its files.
- `build` is for a build outside bbport (the ready-to-use file is made this way).

## Configuration

Edit [`config/repair-tool.json`](../config/repair-tool.json) (comments allowed), then run the install again. The tool
reads it when it builds the mod; the game never does. Without the file, or without a key, the default applies.

```json
{
  "bulletCost": 6,
  "icon": "repair-powder.png"
}
```

- **`bulletCost`**: Quicksilver Bullets consumed per use, an integer from 4 to 6 (default 6). Anything else stops the
  build with an error. The cost also appears in the item's texts.
- **`icon`**: a PNG image, path relative to the settings file; `null` or absent keeps the Empty Phantasm Shell's icon.
  The image is **not provided**: the shipped file names `repair-powder.png`, and the tool warns that it is missing and
  keeps the default icon until you put your own beside the file. The image is framed and fitted into the game's icon
  sizes.
- **Errors**: broken JSON, or a value out of range, stop the build; the defaults never silently replace a file you
  wrote.

### `local.settings.json`

Beside the executable (from a clone: beside the built one, in `bin`), optional, per machine; copy
`local.settings.example.json`:

| Key | Role |
|---|---|
| `bbportDir` | bbport's folder, instead of the detection |
| `gameDir` | the game to read, instead of the launcher's |

## Compatibility

- **Stacking.** The tool builds on top of what bbport loaded at its last start (`last_run.log`): the game, bbport's
  generated layers, `<game>-mods`, then the enabled mods in their order. Another mod that changes `gameparam`, the
  common events or the item texts is therefore kept. Two conditions: **RepairTool loads last** in "Mods & patches"
  (the tool warns otherwise), and you **run the install again** after adding or changing another mod.
- **Layers gone.** A layer of the last start whose folder no longer exists is skipped, with a warning.
- **A folder in the way.** If `mods\RepairTool` exists without the tool's manifest, the install stops: rename it first.
- **Ready-to-use file.** Whole-file replacement: no stacking with a mod that replaces the same files (see
  [Install](#ready-to-use-nexus-mods)).
- **Online.** Only local game files change, nothing is sent to the server. No executable patch: bbport disables those
  online, not file mods.
- **Saves.** Not touched by the tool. Remove the Repair Powder before uninstalling.

## Test in game

1. Start the game under bbport, go to the Hunter's Dream and check the Bath Messengers' list: **Repair Powder** (Poudre
   de réparation in French) for 3000 echoes. Buy it, and put it in a quick item slot.
2. Take a worn right-hand weapon, and keep at least 6 Quicksilver Bullets (or your configured cost).
3. Use the tool.
4. Expected: a halo of about 2 seconds on the weapon, durability back to full on **both** right-hand weapons, and the
   bullets reduced by the configured cost.

## Development

Requires the .NET 10 SDK or newer, and the formats submodule: clone with `--recurse-submodules` (or
`git submodule update --init`).

```sh
dotnet build BloodborneRepairTool.slnx   # warnings are errors
dotnet test BloodborneRepairTool.slnx    # tests on game files are skipped without BB_GAME_DIR
dotnet run --project src/RepairTool -- plan --bbport <bbport>
```

To run the tests against your own dump: `BB_GAME_DIR=<game folder> dotnet test BloodborneRepairTool.slnx`.

| Folder | Content |
|---|---|
| `lib/bloodborne-formats` | Submodule ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): reading and writing the game's formats. A format change is made there, with its byte-exact test on the game's files. |
| `src/RepairTool` | The tool (`bb-repair-tool`): patching, bbport layering, deployment, command line. |
| `tests/RepairTool.Tests` | Unit tests. |
| `config/` | The settings file shipped with the tool. |
| `release/` | Release packaging, the files shipped next to the executable, the ready-to-use build for Nexus Mods (`ready.ps1`, `ready/`), and the Nexus Mods publisher (`nexus/`, `nexus.json`). |
| `docs/` | This sheet, illustrations, Nexus Mods page. |

A new `<Version>` in `Directory.Build.props` reaching `main` is published as a GitHub release once CI passes, then
added to Nexus Mods once its page is declared in `release/nexus.json`. `release/ready.ps1` then builds, on the
maintainer's PC, the ready-to-use file for patch 1.09. See [CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Credits

Thanks to the FromSoftware modding community, whose tools and documentation (Smithbox, WitchyBND, DarkScript3,
Paramdex) map these formats. The tool reads the param definitions shipped with the game itself (PARAMDEF) and depends
on no third-party modding library.

## Legal

Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment. Bloodborne
is a trademark of Sony Interactive Entertainment. This repository and its GitHub releases contain **no game file**:
the tool generates the mod on your machine from your own copy of the game. Only the Nexus Mods page also offers the
mod ready-built for patch 1.09. The generated files (`out/`, `*.dcx`) contain FromSoftware data — do not redistribute
them.

Code under the [MIT license](../LICENSE). The illustrations in `docs/images` show game imagery © FromSoftware / Sony
Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne Legendary Run logo belongs to its project:
neither is covered by the MIT license (see [docs/images/CREDITS.md](images/CREDITS.md)).
