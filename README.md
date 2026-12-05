<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Repair Tool</h1>

<p align="center">
  <i>A Bloodborne mod for <b>bbport</b> and <b>shadPS4</b> — by <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><b>English</b> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon?color=c9a25e&labelColor=131718" alt="Release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Runs on bbport and shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Repair Tool — a hunter tool that repairs your weapons for Quicksilver Bullets" width="100%"></p>

<p align="center">
  A hunter tool, <b>Repair Powder</b>, sold by the Bath Messengers: one use repairs the right-hand weapon in your hand<br>
  for a few Quicksilver Bullets.<br>
  <b>No more running back to the workshop with a worn weapon.</b>
</p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest"><img src="https://img.shields.io/badge/Download%20(GitHub)-ready%20to%20use%20%C2%B7%20tool-9c7c4a?style=for-the-badge&labelColor=131718" alt="Download from GitHub: the mod ready to use, or the tool"></a>
  &nbsp;
  <a href="docs/TECHNICAL.md"><img src="https://img.shields.io/badge/Technical%20sheet-%E2%86%92-c9a25e?style=for-the-badge&labelColor=131718" alt="Technical sheet"></a>
</p>

<p align="center"><img src="docs/images/item.png" alt="The Repair Powder item card: icon, name and texts, and its line in the Bath Messengers' shop" width="100%"></p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Buy Repair Powder from the Bath Messengers, use it, the weapon in your hand is repaired" width="100%"></p>

**Repair Powder** (**Poudre de réparation** in the French game) goes on sale at the Bath Messengers in the Hunter's
Dream, for 3000 Blood Echoes, in all five of their lineups: it is always available. Equip it as a hunter tool and use
it like a paper: a 2-second halo shows on your weapon, and **the right-hand weapon in your hand is repaired**.
Confirmed in game on bbport: purchase, repair and icon. **shadPS4 uses the same game files but has not been tested in
game yet.** Didn't work for you?
[Open an issue](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/issues/new?template=bug_report.yml).

- **Cost**: each use consumes **4 to 6 Quicksilver Bullets**, 6 by default. Set it in
  [`config/repair-tool.json`](config/repair-tool.json) (`bulletCost`).
- **Weapon repaired**: the right-hand weapon in your hand, by default. To repair **both right-hand weapons** instead, as
  in 1.0.1, set `repair` to `"both"` in the same file, or take the alternative ready-to-use file (see Install).
- **Any weapon**, elemental gems included: the papers' use limits are removed. Firearms do not wear out.
- **Replaces the effect of an active paper** on the weapon, like another paper would.
- **Icon**: Dark Souls III's Repair Powder, shipped with the tool (`config/repair-powder.png`). Use your own PNG image
  (`icon` in the same file), or `null` for the Empty Phantasm Shell's.

## Install

<p align="center"><img src="docs/images/install.png" alt="Three ways to install: ready to use from GitHub or Nexus Mods, with the tool from GitHub, or with the Bloodborne Legendary Run Windows app" width="100%"></p>

Requires **bbport** or **shadPS4** and Bloodborne PS4 (CUSA03173, patch 1.09). Pick **one target per game**: bbport
also loads shadPS4's `<game>-mods` folder, so installing for both would add the mod twice. Three ways:

### 1. Ready to use, from GitHub or Nexus Mods

The mod already built for patch 1.09, with the default settings (6 bullets, the Repair Powder icon), which repairs the
weapon in your hand: `bb-repair-tool-<version>-ready-1.09.zip` from the
[latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest), or the same
file on [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/858). It is a plain archive, no executable.

**Alternative: both right-hand weapons.** `bb-repair-tool-<version>-ready-both-1.09.zip` is the same mod, but one use
repairs both right-hand weapons, as in 1.0.1. It is on the same release, and on Nexus Mods as an optional file. Install
**only one of the two files**: both extract to the same folder (`mods\RepairTool` under bbport) or the same files in
`<game>-mods` (shadPS4), so the second replaces the first. The steps below are the same.

- **bbport**: extract it into bbport's `mods` folder so that you get `mods\RepairTool\dvdroot_ps4`, then restart the
  game: bbport enables the new folder by itself.
- **shadPS4**: copy `RepairTool\dvdroot_ps4` into `<game>-mods` so that you get `<game>-mods\dvdroot_ps4`, the folder
  next to the game folder (for `D:\Games\CUSA03173`: `D:\Games\CUSA03173-mods`), **and** copy
  `RepairTool\repair-tool.json` into `<game>-mods\.repair-tool\` (create that folder). Then restart the game. With
  that manifest, the tool recognises the install: it can replace or remove it.

It replaces whole game files (among them `menu/common.tpf.dcx`, the menu atlas), so it does not stack with another mod
that replaces the same ones, menu icon mods included, and under shadPS4 the copy overwrites the other mod's same files
in `-mods` (they are lost, not kept): with other mods, or to set your own bullet cost or icon, take the tool.

### 2. With the tool, from GitHub

The tool builds the mod from **your own dump** on top of your other mods, with your bullet cost and icon. It is
distributed on GitHub only. Under bbport, **launch the game once first**: the tool builds on what bbport loaded at its
last start.

1. **Extract** `bb-repair-tool-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) anywhere —
   **not** into bbport's `mods` folder.
2. *(Optional)* Edit `config\repair-tool.json`: the bullet cost, the weapons repaired (`repair`: `"held"` or
   `"both"`), and your own icon.
3. **Double-click** the script for your target; it shows the folder it uses before installing. Not found, or more than
   one? Drop the folder onto the script instead.
   - **bbport**: `install-bbport.cmd`. It finds bbport next to the game its launcher plays. Drop your bbport folder
     (the one holding `Bloodborne.exe`).
   - **shadPS4**: `install-shadps4.cmd`. It finds Bloodborne among shadPS4's game folders. Drop the game folder
     shadPS4 runs (the one holding `eboot.bin`).
4. **Restart the game.** bbport enables the new `RepairTool` folder by itself; put **RepairTool last** in its "Mods &
   patches" page if you use other mods. shadPS4 reads the mod from `<game>-mods` as is.

`plan-bbport.cmd` and `plan-shadps4.cmd` show what the tool would build, without installing anything. After adding or
changing another mod, run the install again.

> Windows may warn about an unknown publisher: the executable is not code-signed. It is built from this repository by
> GitHub Actions and never connects to the internet. Other systems:
> [build from source](docs/TECHNICAL.md#development). To check the download:
> [verify a release](SECURITY.md#verify-a-release).

### 3. With Bloodborne Legendary Run, Windows app

The [Bloodborne Legendary Run](https://bloodborne-legendary-run.com/en/download) Windows app runs the tool for you: its
**Modding** page downloads `bb-repair-tool-<version>-win-x64.zip` from the latest release and builds the mod from your
own game, with the default settings (6 bullets, the weapon in hand, the Repair Powder icon).

1. **Sign in** and open **Modding**. The app finds bbport (shown as "Bloodborne PC Port") and Bloodborne in
   shadPS4 by itself.
2. **Close** the game and bbport's launcher, then click **Install** next to your target. The build takes 1–2 min.
3. **Launch the game.** The same page shows new versions (**Update**), and enables, disables or uninstalls the mod.

Under bbport, launch the game once first, as for the tool; the mod builds on your other mods, so reinstall it from the
page after changing them. For your own bullet cost, both weapons or your own icon, take the tool. Use one way at a time:
if you installed the mod by hand, uninstall it first. With [Auto-refill from
Storage](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage) as well, install Auto-refill first;
under bbport, launch the game once before installing Repair Tool, so that it builds on top of Auto-refill.

## Uninstall

1. **Sell or throw away every Repair Powder** you carry and keep in storage: without the mod, the game no longer
   knows the item.
2. Remove the mod:
   - **ready to use**: delete `mods\RepairTool` (bbport), or the copied files and `<game>-mods\.repair-tool`
     (shadPS4); or use the tool's scripts below, which recognise it;
   - **with the tool**: **double-click** the script for your target, in the folder you extracted (or drop the same
     folder as for the install):
     - **bbport** — `uninstall-bbport.cmd`: it deletes `mods\RepairTool`, and only if that folder holds the tool's
       manifest;
     - **shadPS4** — `uninstall-shadps4.cmd`: it removes the tool's files from `<game>-mods`, puts back the files of
       other mods it was built on, and removes the folders it leaves empty.
   - **with Bloodborne Legendary Run**: click **Uninstall** on its **Modding** page.
3. **Restart the game.**

The tool removes only what it wrote, and stops without changing anything if a file is not its own (replaced by another
mod since, for instance). Your saves are untouched. If shadPS4 and bbport share one game folder, a mod installed for
shadPS4 is active in bbport too: only `uninstall-shadps4.cmd` removes it.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>Game files</b><br>None in this repository nor in the tool (only an icon image from Dark Souls III): the tool builds the
    mod from your own game files. The ready-to-use file (GitHub releases, Nexus Mods) carries the modified ones, built
    the same way from patch 1.09, and no executable.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local game files change, nothing is sent to the server. No
    executable patch; under bbport, online play is kept.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>The tool builds on top of what the game loads (bbport's layers, or shadPS4's
    update and <code>-mods</code> folder), so it <a href="docs/TECHNICAL.md#compatibility">stacks</a> with mods that
    change the same files. Under bbport, RepairTool must load last.</td>
    <td valign="top"><b>Where it is sold</b><br>Bath Messengers, in the Hunter's Dream: 3000 Blood Echoes, always
    available.</td>
  </tr>
</table>

## Technical sheet

How it works inside, command line, configuration, compatibility, in-game test and development:
**[docs/TECHNICAL.md](docs/TECHNICAL.md)**.

[How it works](docs/TECHNICAL.md#how-it-works) ·
[Command line](docs/TECHNICAL.md#command-line) ·
[Configuration](docs/TECHNICAL.md#configuration) ·
[Compatibility](docs/TECHNICAL.md#compatibility) ·
[Test in game](docs/TECHNICAL.md#test-in-game) ·
[Development](docs/TECHNICAL.md#development)

---

<sub>Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment.
Bloodborne is a trademark of Sony Interactive Entertainment. Code under the [MIT license](LICENSE). The illustrations
show game imagery © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne
Legendary Run logo belongs to its project: neither is covered by the MIT license
([credits](docs/images/CREDITS.md)). Repair Powder icon from Dark Souls III © FromSoftware / Bandai Namco Entertainment, via the Dark Souls Wiki (Fandom); not covered by the MIT license.</sub>
