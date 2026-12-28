# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

## [1.2.1] - 2026-12-28

### Changed

- Restored the Dark Souls III Repair Powder icon from version 1.1.0 in the tool and both ready-to-use downloads.
  The item details, quick slot, inventory and shop all use the original icon again. Repair costs and behavior are unchanged.

## [1.2.0] - 2026-12-05

### Changed

- New icon for the Repair Powder: a whetstone in its leather sheath beside a pouch of powder, an original image made
  for this mod with generative AI. It replaces Dark Souls III's Repair Powder, so the tool, the ready-to-use files
  and the illustrations no longer carry an image from another game. Confirmed in game on bbport. A custom `icon` in
  `config/repair-tool.json` still takes its place.

## [1.1.0] - 2026-12-04

### Changed

- One use of the Repair Powder now repairs only the right-hand weapon in your hand, not both right-hand weapons.
  Confirmed in game on bbport. The item's description says so in every language.

### Added

- `repair` in `config/repair-tool.json`: `"held"` (default) repairs the weapon in hand, `"both"` repairs both
  right-hand weapons, as in 1.0.1 (that variant builds the same files as the 1.0.1 ready-to-use file).
- A second ready-to-use file for patch 1.09, `bb-repair-tool-<version>-ready-both-1.09.zip`, which repairs both
  right-hand weapons; the main one, `bb-repair-tool-<version>-ready-1.09.zip`, repairs the weapon in hand. Both are on
  the GitHub release and on Nexus Mods (the second as an optional file). Install only one.

## [1.0.1] - 2026-12-02

### Fixed

- The item has its Repair Powder icon out of the box: the release now ships `config/repair-powder.png` (Dark Souls
  III's Repair Powder), which the shipped settings name. Until now the image was left out, so the tool warned and kept
  the Empty Phantasm Shell's icon. Set `icon` to `null` to keep the shell's, or point it to your own PNG.
- The ready-to-use file for patch 1.09 carries the Repair Powder icon too: it also replaces
  `menu/menu_knowledge_00184.tpf.dcx` and `menu/common.tpf.dcx`.

### Changed

- Nexus Mods offers only the ready-to-use file, which holds no executable; the tool is downloaded from the GitHub
  releases. For shadPS4, the ready-to-use file's manifest is copied into `<game>-mods\.repair-tool`, so that the tool
  recognises that install.

## [1.0.0] - 2026-12-02

First public release.

### Added

- Repair Powder (Poudre de réparation in the French game), a hunter tool sold by the Bath Messengers in the Hunter's
  Dream for 3000 Blood Echoes, in all five of their lineups: it is always available. Each use repairs both right-hand
  weapons (the game's own repair effect) and shows a 2-second halo on the weapon. Confirmed in game on bbport:
  purchase, repair and icon.
- Cost of 4 to 6 Quicksilver Bullets per use, 6 by default, set by `bulletCost` in `config/repair-tool.json`.
- Works with any weapon, elemental gems included: the papers' use limits are removed. It replaces the effect of an
  active paper on the weapon. Firearms do not wear out.
- Optional custom icon: `icon` in `config/repair-tool.json` names a PNG image, not provided with the tool. Without it,
  the tool warns and keeps the Empty Phantasm Shell's icon. With one, it replaces `menu/menu_knowledge_00184.tpf.dcx`
  and draws cell 184 of the `menu/common.tpf.dcx` atlas (inventory and shop lists).
- `bb-repair-tool` command-line tool: `plan`, `install` and `uninstall`, each for `bbport` or `shadps4`, and `build`.
  Under bbport it builds the mod on top of what bbport loaded at its last start (the game, its generated layers,
  `<game>-mods`, then the enabled mods), so it stacks with other mods that change the same files, and warns when a mod
  loaded after RepairTool would override it. Uninstall removes only a `mods\RepairTool` folder that holds the tool's
  manifest.
- shadPS4 support, untested in game on shadPS4 (confirmed on bbport only; it uses the same game files). The tool
  installs into `<game>-mods\dvdroot_ps4`, the overlay shadPS4 reads before the update and the game, and builds on what
  shadPS4 loads (the game, its update, other mods' files already in `-mods`): a file of another mod is built on, kept
  in `<game>-mods\.repair-tool\base` and put back on uninstall. The tool's files are recorded in
  `<game>-mods\.repair-tool\repair-tool.json`; if one was replaced since, install and uninstall refuse and change
  nothing. Uninstall removes only the tool's files and the folders left empty.
- bbport and shadPS4 on one game: bbport loads `<game>-mods` too, so a shadPS4 install is active in bbport as well (the
  tool warns, and only `uninstall shadps4` removes it), and `install bbport` and `plan bbport` refuse while it is
  there.
- Folders found by themselves: bbport next to the game its launcher plays, and the game from the launcher; Bloodborne
  among shadPS4's game folders (`General.install_dirs` of its `config.json`); or named by `--bbport` and `--game`, or by
  `local.settings.json` (`bbportDir`, `gameDir`, `shadps4GameDir`). None found, or several: the tool stops and asks
  for the folder.
- Self-contained Windows release with double-click scripts for each target (`install-bbport.cmd`,
  `uninstall-bbport.cmd`, `plan-bbport.cmd`, `install-shadps4.cmd`, `uninstall-shadps4.cmd`, `plan-shadps4.cmd`).
- Ready-to-use file for patch 1.09 (default settings), for Nexus Mods: extracted into bbport's `mods` folder, or, for
  shadPS4, its `dvdroot_ps4` folder copied into `<game>-mods` and its manifest into `<game>-mods\.repair-tool`.
