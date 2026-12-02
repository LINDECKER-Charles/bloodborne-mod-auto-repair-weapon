# Fiche technique — Repair Tool

[English](TECHNICAL.md) · **Français** · [← Retour au README](../README.fr.md)

## En bref

| Caractéristique | Détail |
|---|---|
| **Jeu** | Bloodborne (PS4), CUSA03173 — version 1.09 |
| **Tourne sur** | bbport uniquement (Windows), jamais shadPS4 |
| **Objet** | Poudre de réparation (Repair Powder dans les autres langues), objet 1340, outil de chasseur, 3000 échos chez les Messagers du bain |
| **Effet** | effet 1330 du jeu (répare les deux armes de main droite) + un halo de 2 secondes |
| **Coût** | 4 à 6 Balles de vif-argent par usage, 6 par défaut (`bulletCost`) |
| **Fichiers remplacés** | `param/gameparam/gameparam.parambnd.dcx`, `event/common.emevd.dcx`, `msg/<langue>/item.msgbnd.dcx` pour chaque langue (22 dans la version 1.09) ; avec une icône perso, aussi `menu/menu_knowledge_00184.tpf.dcx` et `menu/common.tpf.dcx` |
| **Outil** | `bb-repair-tool`, exécutable Windows x64 autonome, hors ligne, compilé avec .NET 10 |
| **Téléchargements** | l'outil (release GitHub, Nexus Mods), et un fichier prêt à l'emploi pour la version 1.09 (Nexus Mods, à publier) |
| **Fichiers du jeu distribués** | aucun sur GitHub ; seul le fichier prêt à l'emploi de Nexus Mods porte des fichiers modifiés |

**Sommaire** — [Principe](#principe) · [Prérequis](#prérequis) · [Installation](#installation) ·
[Ligne de commande](#ligne-de-commande) · [Configuration](#configuration) · [Compatibilité](#compatibilité) ·
[Tester en jeu](#tester-en-jeu) · [Développement](#développement) · [Remerciements](#remerciements) ·
[Mentions légales](#mentions-légales)

## Principe

L'outil ajoute un objet au jeu et l'évènement qui lui donne son effet. Tout est cloné depuis des lignes et des
évènements que le jeu possède déjà ; aucune ligne existante n'est modifiée.

| Quoi | ID | Construit depuis | Changé |
|---|---:|---|---|
| Objet (`EquipParamGoods`) | 1340 | 1310, Carapace de fantasme vide | l'animation de papier et le coût en balles sont conservés ; son effet vise le marqueur (7210091) au lieu d'un enchantement ; aucune catégorie de limite d'usage, donc toute arme l'accepte, gemmes élémentaires comprises ; aucune exigence de caractéristique ; pas un outil de chasseur du trophée ; icône si tu fournis une image ; `bulletConsumeNum` tiré des réglages |
| Halo (`SpEffectParam`) | 7210090 | 1080, un buff d'arme de la famille des papiers | dure 2 secondes, sans son bonus de dégâts magiques ; étant un buff d'arme, il remplace l'effet d'un papier actif |
| Marqueur (`SpEffectParam`) | 7210091 | 13101, un effet neutre sur soi | aucune catégorie, dure 1 seconde : il ne remplace rien sur le joueur |
| Lignes de boutique (`ShopLineupParam`) | 100018, 110018, 120018, 130018, 140018 | la ligne du Galet de chaque assortiment (x0003), toujours en vente | objet 1340, prix 3000, stock illimité, aucun drapeau de déblocage |
| Évènement (`common.emevd`) | 72100900 | — | lancé par l'évènement 0 |
| Textes (`item.msgbnd`, toutes les langues) | 1340 | — | nom, description courte et légende : français pour le jeu en français, anglais pour toute autre langue |

Le script des Messagers du bain ouvre l'un des cinq assortiments de 10000 lignes, selon la progression du jeu :
l'outil a une ligne dans chacun, donc l'objet est toujours disponible.

**L'évènement.** Utiliser l'outil pose le marqueur sur le joueur. L'évènement 72100900 (ajouté à l'évènement 0 du jeu,
qui s'exécute à chaque chargement de carte) attend le marqueur, donne l'effet 1330 (la réparation des deux armes de
main droite du jeu) et le halo, attend la fin du marqueur, puis recommence. Le patcher refuse un `common.emevd` dont
l'évènement 0 peut se terminer avant la ligne ajoutée, ou qui contient déjà l'évènement.

**L'icône.** Par défaut l'objet prend celle de la Carapace de fantasme vide. Avec un PNG (`icon`), l'outil le dessine,
en BC7 avec le tiling PS4, à deux endroits : l'image utilisée par le détail de l'objet et l'emplacement d'objet rapide
(`menu/menu_knowledge_00184.tpf.dcx`, une icône du jeu qu'aucun objet n'utilise), et la case 184 de l'atlas de petites
icônes `menu/common.tpf.dcx`, utilisée par les listes d'inventaire et de boutique. Il refuse de dessiner dans une case
qui contient déjà une icône.

**Garde-fous.** Chaque ID ajouté doit être libre dans les fichiers de base, sinon la génération s'arrête (autre mod, ou
fichier déjà construit par cet outil). Aucun octet du jeu n'entre dans le dépôt : l'outil lit tes fichiers et écrit le
mod à côté de bbport.

```mermaid
flowchart LR
    game["Ton jeu<br/>(CUSA03173)"] --> layers["Ce que bbport a chargé<br/>last_run.log : couches générées,<br/>&lt;jeu&gt;-mods, mods actifs"]
    layers --> patch["Clonage des lignes, évènement,<br/>textes, icône"]
    patch --> mod["mods\RepairTool<br/>+ repair-tool.json"]
```

## Prérequis

- **bbport** (Windows), qui lance Bloodborne CUSA03173 en version 1.09. **Lancer le jeu une fois sous bbport** avant la
  première installation : l'outil lit le `last_run.log` de bbport.
- Outil : ton propre dump de Bloodborne (le dossier qui contient `eboot.bin` et `dvdroot_ps4`), et Windows pour la
  release. Autres systèmes : compiler depuis les sources (voir [Développement](#développement)).

## Installation

### Avec l'outil

1. Télécharger `bb-repair-tool-<version>-win-x64.zip` depuis la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) et
   l'extraire où tu veux — **pas** dans le dossier `mods` de bbport. Il contient `bb-repair-tool/` :
   `bb-repair-tool.exe`, `config/repair-tool.json`, `local.settings.example.json`, `LICENSE`, `README.txt`,
   `install-bbport.cmd`, `uninstall-bbport.cmd` et `plan.cmd`.
2. Double-cliquer `install-bbport.cmd`. L'outil installe dans `<bbport>\mods\RepairTool`, avec un manifeste,
   `repair-tool.json`.
3. Relancer le jeu. bbport active de lui-même un nouveau dossier de mod (page « Mods & patches » du launcher) ; placer
   **RepairTool en dernier** si tu utilises d'autres mods.

Les `.cmd` acceptent un dossier bbport glissé dessus. Relancer l'installation après avoir ajouté ou modifié un autre
mod, ou modifié `config/repair-tool.json`.

**Trouver bbport.** Le dossier vient du premier de : `--bbport`, `bbportDir` de `local.settings.json` (copier
`local.settings.example.json`, à côté de l'exécutable), puis la détection — le dossier bbport est cherché au-dessus et à
côté du `game_dir` du launcher de bbport (`%APPDATA%\bbport-launcher\settings.json` ; seules ses clés de chemin sont
lues), puis au-dessus de l'outil (release extraite dans bbport). Un dossier bbport contient `Bloodborne.exe` et
`scripts\mods.py`. Rien trouvé, ou plusieurs candidats : l'outil s'arrête et demande le dossier.

**Trouver le jeu.** `--game`, sinon `gameDir` de `local.settings.json`, sinon le jeu du launcher bbport, sinon
`<bbport>\rom`.

> Les messages de la console sont en français. Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé.
> Il est compilé depuis ce dépôt par GitHub Actions et ne se connecte jamais à internet. Pour vérifier qu'un
> téléchargement est bien ce build : [Verify a release](../SECURITY.md#verify-a-release) (en anglais).

### Prêt à l'emploi (Nexus Mods)

Le fichier `bb-repair-tool-<version>-ready-1.09.zip` contient un dossier, `RepairTool` : `dvdroot_ps4/...` (le mod tel
que bbport le charge), `repair-tool.json` (le manifeste de l'outil) et un README. Il est construit depuis la version
1.09 seule, avec les réglages par défaut (6 balles, icône par défaut), sur le poste du mainteneur par
`release/ready.ps1`.

L'extraire dans le dossier `mods` de bbport pour obtenir `mods\RepairTool\dvdroot_ps4`, puis relancer le jeu. Il
remplace les fichiers ci-dessus en entier : impossible de le combiner avec un autre mod qui remplace les mêmes (par
exemple le fichier prêt à l'emploi d'Auto-refill from Storage, qui remplace `gameparam`). Prendre alors l'outil : il
cumule. L'outil reconnaît le manifeste : `install` remplace ce dossier et `uninstall` le retire.

### Désinstallation

1. **Vendre ou jeter toutes les Poudres de réparation**, portées et au stockage : sans le mod, le jeu ne connaît plus
   l'objet.
2. Double-cliquer `uninstall-bbport.cmd` : il supprime `mods\RepairTool`, et seulement si le dossier porte le
   manifeste de l'outil (sinon il s'arrête sans rien supprimer). Pour le fichier prêt à l'emploi, supprimer le dossier
   revient au même.
3. Relancer le jeu.

Les sauvegardes ne sont pas touchées par l'outil.

## Ligne de commande

Les `.cmd` sont des raccourcis de `bb-repair-tool.exe` :

```sh
bb-repair-tool plan      [--bbport <dossier>] [--game <dossier>] [--config <fichier>]   # réglages, couches du dernier lancement, base de chaque fichier
bb-repair-tool install   [--bbport <dossier>] [--game <dossier>] [--config <fichier>]   # construit puis installe dans mods\RepairTool
bb-repair-tool uninstall [--bbport <dossier>] [--game <dossier>]
bb-repair-tool build     --game <dossier> --out <dossier> [--config <fichier>]          # construit depuis le jeu seul (sans couches bbport) dans <out>\RepairTool
bb-repair-tool --version
```

- `--bbport` : le dossier de bbport (voir [Trouver bbport](#avec-loutil)).
- `--game` : le jeu à lire ; par défaut celui de `local.settings.json`, puis celui du launcher bbport, puis
  `<bbport>\rom`.
- `--config` : le fichier de réglages ; par défaut `config\repair-tool.json` à côté de l'exécutable. Sans le fichier,
  les réglages par défaut s'appliquent.
- `plan` affiche les réglages, les couches du dernier lancement de bbport dans l'ordre de chargement, celles dont le
  dossier a disparu, et pour chaque fichier que le mod écrirait, la couche sur laquelle il est construit. Rien n'est
  écrit.
- `install` prévient quand une couche chargée après RepairTool remplace l'un de ses fichiers.
- `build` sert à une construction hors de bbport (le fichier prêt à l'emploi se fait ainsi).

## Configuration

Éditer [`config/repair-tool.json`](../config/repair-tool.json) (commentaires acceptés), puis relancer l'installation.
L'outil le lit quand il génère le mod ; le jeu ne le lit jamais. Sans le fichier, ou sans une clé, la valeur par défaut
s'applique.

```json
{
  "bulletCost": 6,
  "icon": "repair-powder.png"
}
```

- **`bulletCost`** : Balles de vif-argent consommées par usage, un entier de 4 à 6 (6 par défaut). Toute autre valeur
  arrête la génération avec une erreur. Le coût figure aussi dans les textes de l'objet.
- **`icon`** : une image PNG, chemin relatif au fichier de réglages ; `null` ou absent garde l'icône de la Carapace de
  fantasme vide. L'image **n'est pas fournie** : le fichier livré nomme `repair-powder.png`, et l'outil prévient
  qu'elle est absente et garde l'icône par défaut tant que tu n'as pas déposé la tienne à côté. L'image est cadrée et
  ajustée aux tailles d'icônes du jeu.
- **Erreurs** : un JSON cassé, ou une valeur hors limites, arrêtent la génération ; les valeurs par défaut ne
  remplacent jamais en silence un fichier que tu as écrit.

### `local.settings.json`

À côté de l'exécutable (depuis un clone : à côté de celui compilé, dans `bin`), facultatif, propre à la machine ; copier
`local.settings.example.json` :

| Clé | Rôle |
|---|---|
| `bbportDir` | le dossier de bbport, à la place de la détection |
| `gameDir` | le jeu à lire, à la place de celui du launcher |

## Compatibilité

- **Cumul.** L'outil construit par-dessus ce que bbport a chargé à son dernier lancement (`last_run.log`) : le jeu, les
  couches générées de bbport, `<jeu>-mods`, puis les mods actifs dans leur ordre. Un autre mod qui modifie `gameparam`,
  les évènements communs ou les textes d'objets est donc conservé. Deux conditions : **RepairTool est chargé en
  dernier** dans « Mods & patches » (l'outil prévient sinon), et tu **relances l'installation** après avoir ajouté ou
  modifié un autre mod.
- **Couche disparue.** Une couche du dernier lancement dont le dossier n'existe plus est ignorée, avec un avertissement.
- **Dossier en travers.** Si `mods\RepairTool` existe sans le manifeste de l'outil, l'installation s'arrête : le
  renommer d'abord.
- **Fichier prêt à l'emploi.** Remplacement de fichiers entiers : pas de cumul avec un mod qui remplace les mêmes (voir
  [Installation](#prêt-à-lemploi-nexus-mods)).
- **En ligne.** Seuls des fichiers de jeu locaux changent, rien n'est envoyé au serveur. Pas de patch de
  l'exécutable : bbport désactive ces patchs en ligne, pas les fichiers de mods.
- **Sauvegardes.** Non touchées par l'outil. Retirer les Poudres de réparation avant de désinstaller.

## Tester en jeu

1. Lancer le jeu sous bbport, aller au Rêve du chasseur et regarder la liste des Messagers du bain : **Poudre de
   réparation** (Repair Powder dans les autres langues) à 3000 échos. L'acheter et la mettre dans un emplacement
   d'objet rapide.
2. Prendre une arme de main droite usée, et garder au moins 6 Balles de vif-argent (ou le coût que tu as réglé).
3. Utiliser l'outil.
4. Attendu : un halo d'environ 2 secondes sur l'arme, la solidité revenue au maximum sur **les deux** armes de main
   droite, et les balles diminuées du coût réglé.

## Développement

SDK .NET 10 ou plus récent, et le sous-module des formats : cloner avec `--recurse-submodules` (ou
`git submodule update --init`).

```sh
dotnet build BloodborneRepairTool.slnx   # les warnings sont des erreurs
dotnet test BloodborneRepairTool.slnx    # les tests sur fichiers du jeu sont ignorés sans BB_GAME_DIR
dotnet run --project src/RepairTool -- plan --bbport <bbport>
```

Pour lancer les tests sur ton dump : `BB_GAME_DIR=<dossier du jeu> dotnet test BloodborneRepairTool.slnx`.

| Dossier | Contenu |
|---|---|
| `lib/bloodborne-formats` | Sous-module ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)) : lecture et écriture des formats du jeu. Une évolution de format s'y fait, avec son test à l'octet près sur les fichiers du jeu. |
| `src/RepairTool` | L'outil (`bb-repair-tool`) : patch, couches bbport, déploiement, ligne de commande. |
| `tests/RepairTool.Tests` | Tests unitaires. |
| `config/` | Le fichier de réglages livré avec l'outil. |
| `release/` | Assemblage de la release, fichiers livrés à côté de l'exécutable, mod prêt à l'emploi pour Nexus Mods (`ready.ps1`, `ready/`) et publication sur Nexus Mods (`nexus/`, `nexus.json`). |
| `docs/` | Cette fiche, illustrations, page Nexus Mods. |

Une nouvelle `<Version>` de `Directory.Build.props` arrivée sur `main` est publiée en release GitHub une fois la CI
passée, puis ajoutée sur Nexus Mods une fois sa page déclarée dans `release/nexus.json`. `release/ready.ps1` construit
ensuite, sur le poste du mainteneur, le fichier prêt à l'emploi pour la version 1.09. Voir
[CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Remerciements

Merci à la communauté du modding FromSoftware, dont les outils et la documentation (Smithbox, WitchyBND, DarkScript3,
Paramdex) cartographient ces formats. L'outil lit les définitions de params livrées avec le jeu lui-même (PARAMDEF) et
ne dépend d'aucune bibliothèque de modding tierce.

## Mentions légales

Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Ce dépôt et ses releases GitHub ne contiennent **aucun
fichier du jeu** : l'outil génère le mod sur ta machine depuis ta propre copie du jeu. Seule la page Nexus Mods propose
aussi le mod déjà construit pour la version 1.09. Les fichiers générés (`out/`, `*.dcx`) contiennent des données de
FromSoftware : ne pas les redistribuer.

Code sous [licence MIT](../LICENSE). Les illustrations de `docs/images` montrent des images du jeu © FromSoftware / Sony
Interactive Entertainment, via bloodborne-wiki.com, et le logo Bloodborne Legendary Run appartient à son projet : ni
les unes ni l'autre ne relèvent de la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
