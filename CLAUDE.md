# Bloodborne — Repair tool

Mod Bloodborne (PS4 1.09, bbport en ligne et shadPS4) : un outil de chasseur qui répare l'arme de main droite tenue en
main (`repair` : `held`, par défaut) ou les deux armes de main droite (`both`) contre des balles de vif-argent (4 à 6,
`config/repair-tool.json`). Deux fichiers prêts à l'emploi par release, un par réglage `repair`. Généré par un patcher C# depuis les fichiers que le jeu charge :
pour bbport, les couches de son dernier lancement (jeu, couches générées, autres mods) ; pour shadPS4, le jeu, sa mise
à jour et les fichiers des autres mods de `<jeu>-mods`.

- Formats : sous-module `lib/bloodborne-formats` (dépôt public `bloodborne-formats`). Une évolution de format s'y
  fait, avec son test à l'octet près sur les fichiers du jeu ; ne pas pousser le sous-module sans accord.
- Base de connaissance (locale, gitignorée) : `F:\Git\bloodborne-mod-auto-from-storage\kb\` — journal du mod
  `kb/journal/2026-12-02-outil-reparation.md`, format ESD `kb/09-format-esd.md`. Y consigner chaque fait nouveau
  ([vérifié] / [hypothèse]).
- Ne jamais versionner de fichier du jeu, d'extrait binaire du jeu ni de sortie générée. Lecture seule sur le dump et
  sur bbport, hors du dossier `mods\RepairTool` que l'outil crée. Tests et essais shadPS4 sur un dossier temporaire ou un
  jeu de travail, jamais sur `<dump>-mods` (bbport le charge aussi). Le `settings.json` du launcher bbport contient des
  identifiants : n'en lire que les clés de chemin.
- Le code ESD s'écrit d'après `kb/09-format-esd.md`, jamais d'après `esd.py` de bbport (GPL).
- Après modification : `dotnet build BloodborneRepairTool.slnx` (warnings = erreurs) et
  `dotnet test BloodborneRepairTool.slnx` (avec `BB_GAME_DIR` vers le jeu, sinon les tests du jeu sont ignorés).

## commit

Carte `chemin → scope` (Conventional Commits en français). Les tests prennent le scope du code testé.

| Chemin | Scope |
|---|---|
| `src/RepairTool/Patching/**`, `src/RepairTool/ModIds.cs`, `config/**` | `patch` |
| `src/RepairTool/Layering/**`, `src/RepairTool/Deployment/**` | `deploy` |
| `src/RepairTool/` (autres fichiers) | `cli` |
| `release/**` | `release` |
| `README*.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`, `CLAUDE.md`, `docs/**` | `docs` |
| `.github/workflows/**`, `.github/dependabot.yml` | `ci` (sans scope) |
| `lib/bloodborne-formats` (sous-module) | `build(deps)` |
| `*.slnx`, `Directory.*.props`, `global.json`, `nuget.config`, `.gitignore`, `.gitattributes`, `local.settings.example.json`, `LICENSE`, `.github/ISSUE_TEMPLATE/**` | `build` / `chore` (sans scope) |
