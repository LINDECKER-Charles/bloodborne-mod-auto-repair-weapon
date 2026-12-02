<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Repair Tool</h1>

<p align="center">
  <i>A Bloodborne mod for <b>bbport</b> — by <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><b>English</b> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon?color=c9a25e&labelColor=131718" alt="Release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport-9c7c4a?labelColor=131718" alt="Runs on bbport">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Repair Tool — a hunter tool that repairs your weapons for Quicksilver Bullets" width="100%"></p>

<p align="center">
  A hunter tool, <b>Repair Powder</b>, sold by the Bath Messengers: one use repairs both of your right-hand weapons<br>
  for a few Quicksilver Bullets.<br>
  <b>No more running back to the workshop with a worn weapon.</b>
</p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest"><img src="https://img.shields.io/badge/Tool-Windows%20x64-9c7c4a?style=for-the-badge&labelColor=131718" alt="The tool, for Windows x64"></a>
  &nbsp;
  <a href="docs/TECHNICAL.md"><img src="https://img.shields.io/badge/Technical%20sheet-%E2%86%92-c9a25e?style=for-the-badge&labelColor=131718" alt="Technical sheet"></a>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Buy Repair Powder from the Bath Messengers, use it, both right-hand weapons are repaired" width="100%"></p>

**Repair Powder** (**Poudre de réparation** in the French game) goes on sale at the Bath Messengers in the Hunter's
Dream, for 3000 Blood Echoes, in all five of their lineups: it is always available. Equip it as a hunter tool and use
it like a paper: a 2-second halo shows on your weapon, and **both right-hand weapons are repaired** — the game's own
repair effect. Confirmed in game (bbport): purchase, repair and icon. Didn't work for you?
[Open an issue](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/issues/new?template=bug_report.yml).

- **Cost**: each use consumes **4 to 6 Quicksilver Bullets**, 6 by default. Set it in
  [`config/repair-tool.json`](config/repair-tool.json) (`bulletCost`).
- **Any weapon**, elemental gems included: the papers' use limits are removed. Firearms do not wear out.
- **Replaces the effect of an active paper** on the weapon, like another paper would.
- **Icon**: the Empty Phantasm Shell's by default, or your own PNG image (`icon` in the same file).

## Install

<p align="center"><img src="docs/images/install.png" alt="Install: extract the tool, double-click install-bbport.cmd, then restart the game" width="100%"></p>

Requires **bbport** (Windows) and **your own dump** of Bloodborne (CUSA03173, patch 1.09). **Launch the game once
under bbport first**: the tool builds on what bbport loaded at its last start.

1. **Extract** `bb-repair-tool-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) anywhere —
   **not** into bbport's `mods` folder.
2. *(Optional)* Edit `config\repair-tool.json`: the bullet cost, and your own icon.
3. **Double-click** `install-bbport.cmd`. The tool finds bbport next to the game its launcher plays and shows the
   folder it uses. Not found, or more than one? Drop your bbport folder (the one holding `Bloodborne.exe`) onto the
   script instead.
4. **Restart the game.** bbport enables the new `RepairTool` folder by itself. In its "Mods & patches" page, put
   **RepairTool last** if you use other mods.

`plan.cmd` shows what the tool would build, without installing anything. After adding or changing another mod, run
`install-bbport.cmd` again.

A **ready-to-use file** (patch 1.09, default settings: 6 bullets, default icon) will also be published on Nexus Mods:
extract it into bbport's `mods` folder so that you get `mods\RepairTool\dvdroot_ps4`. It replaces whole game files, so
it does not stack with another mod that replaces the same ones: take the tool in that case.

> Windows may warn about an unknown publisher: the executable is not code-signed. It is built from this repository by
> GitHub Actions and never connects to the internet. Other systems:
> [build from source](docs/TECHNICAL.md#development).

## Uninstall

1. **Sell or throw away every Repair Powder** you carry and keep in storage: without the mod, the game no longer
   knows the item.
2. **Double-click** `uninstall-bbport.cmd`, in the folder you extracted (or drop the same folder as for the install):
   it deletes `mods\RepairTool`, and only if that folder holds the tool's manifest.
3. **Restart the game.**

Your saves are untouched by the tool.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>Game files</b><br>None in this repository nor its releases: the tool builds the
    mod from your own game files. The ready-to-use file on Nexus Mods carries the modified ones, built the same way
    from patch 1.09.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local game files change, nothing is sent to the server. No
    executable patch.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>The tool builds on top of what bbport loaded, so it
    <a href="docs/TECHNICAL.md#compatibility">stacks</a> with mods that change the same files, as long as RepairTool
    loads last.</td>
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
([credits](docs/images/CREDITS.md)).</sub>
