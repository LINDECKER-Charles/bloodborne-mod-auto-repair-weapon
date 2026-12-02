# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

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
- `bb-repair-tool` command-line tool: `plan`, `install`, `uninstall` and `build`. It builds the mod on top of what
  bbport loaded at its last start (the game, its generated layers, `<game>-mods`, then the enabled mods), so it stacks
  with other mods that change the same files, and warns when a mod loaded after RepairTool would override it.
  Uninstall removes only a `mods\RepairTool` folder that holds the tool's manifest.
- Folders found by themselves: bbport next to the game its launcher plays, and the game from the launcher; or named by
  `--bbport` and `--game`, or by `local.settings.json`. None found, or several: the tool stops and asks for the
  folder.
- Self-contained Windows release with double-click scripts (`install-bbport.cmd`, `uninstall-bbport.cmd`, `plan.cmd`).
- Ready-to-use file for patch 1.09 (default settings), to be published on Nexus Mods.
