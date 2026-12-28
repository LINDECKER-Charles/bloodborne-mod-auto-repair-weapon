# Fiche technique — Repair Tool

[English](TECHNICAL.md) · **Français** · [← Retour au README](../README.fr.md)

## En bref

| Caractéristique | Détail |
|---|---|
| **Jeu** | Bloodborne (PS4), CUSA03173 — version 1.09 |
| **Tourne sur** | bbport (confirmé en jeu), shadPS4 (mêmes fichiers du jeu, pas encore testé en jeu) — Windows |
| **Objet** | Poudre de réparation (Repair Powder dans les autres langues), objet 1340, outil de chasseur, 3000 échos chez les Messagers du bain |
| **Effet** | par défaut l'effet 7210092 du mod, un clone de l'effet 3969 du jeu, « Weapon Repair » (nom Paramdex), inutilisé : répare l'arme de main droite tenue en main ; avec `repair: "both"`, l'effet 1330 du jeu, qui répare les deux armes de main droite ; plus un halo de 2 secondes |
| **Coût** | 4 à 6 Balles de vif-argent par usage, 6 par défaut (`bulletCost`) |
| **Fichiers remplacés** | `param/gameparam/gameparam.parambnd.dcx`, `event/common.emevd.dcx`, `msg/<langue>/item.msgbnd.dcx` pour chaque langue (22 dans la version 1.09) ; avec une icône (par défaut), aussi `menu/menu_knowledge_00184.tpf.dcx` et `menu/common.tpf.dcx` : 26 fichiers, 24 avec `icon: null` |
| **Outil** | `bb-repair-tool`, exécutable Windows x64 autonome, hors ligne, compilé avec .NET 10 |
| **Téléchargements** | chaque release GitHub : l'outil et deux fichiers prêts à l'emploi pour la version 1.09 (l'arme tenue en main, ou les deux armes de main droite) ; [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/858) : les fichiers prêts à l'emploi seuls (le principal, et la variante comme fichier facultatif) |
| **Fichiers du jeu distribués** | aucun dans le dépôt ni dans l'archive de l'outil (qui livre une image d'icône de Dark Souls III, `config/repair-powder.png`) ; seuls les fichiers prêts à l'emploi (releases GitHub, Nexus Mods) portent des fichiers modifiés, et aucun exécutable |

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
| Réparation (`SpEffectParam`), `repair: "held"` seulement | 7210092 | 3969, « Weapon Repair » (nom Paramdex), inutilisé dans le jeu | type d'effet `stateInfo` 26 (le type de la pierre à aiguiser de Demon's Souls), `wepParamChange` 1 (arme de main droite) ; seul `insideDurability` est réglé, à −150, la valeur de 1330. Vérifié en jeu : seule l'arme tenue en main est réparée |
| Lignes de boutique (`ShopLineupParam`) | 100018, 110018, 120018, 130018, 140018 | la ligne du Galet de chaque assortiment (x0003), toujours en vente | objet 1340, prix 3000, stock illimité, aucun drapeau de déblocage |
| Évènement (`common.emevd`) | 72100900 | — | lancé par l'évènement 0 |
| Textes (`item.msgbnd`, toutes les langues) | 1340 | — | nom, description courte et légende : français pour le jeu en français, anglais pour toute autre langue ; ils disent quelles armes sont réparées, selon `repair` |

Le script des Messagers du bain ouvre l'un des cinq assortiments de 10000 lignes, selon la progression du jeu :
l'outil a une ligne dans chacun, donc l'objet est toujours disponible.

**L'évènement.** Utiliser l'outil pose le marqueur sur le joueur. L'évènement 72100900 (ajouté à l'évènement 0 du jeu,
qui s'exécute à chaque chargement de carte) attend le marqueur, donne l'effet de réparation et le halo, attend la fin du
marqueur, puis recommence. L'effet de réparation est le 7210092 du mod (l'arme tenue en main) par défaut, ou, avec
`repair: "both"`, le 1330 du jeu (« Weapon and Armor Repair » dans Paramdex, `insideDurability` −150, `stateInfo` 146),
sans ligne propre : cette construction est identique à l'octet près au fichier prêt à l'emploi de la 1.0.1, textes de
l'objet compris. Le patcher refuse un `common.emevd` dont l'évènement 0 peut se terminer avant la ligne ajoutée, ou qui
contient déjà l'évènement.

**L'icône.** Le fichier de réglages livré nomme `repair-powder.png`, l'icône de la Poudre de réparation de Dark Souls III :
c'est le défaut. Avec `icon: null`, l'objet garde celle de la Carapace de fantasme vide, son modèle. Avec un PNG (`icon`),
l'outil le dessine,
en BC7 avec le tiling PS4, à deux endroits : l'image utilisée par le détail de l'objet et l'emplacement d'objet rapide
(`menu/menu_knowledge_00184.tpf.dcx`, une icône du jeu qu'aucun objet n'utilise), et la case 184 de l'atlas de petites
icônes `menu/common.tpf.dcx`, utilisée par les listes d'inventaire et de boutique. Il refuse de dessiner dans une case
qui contient déjà une icône.

**Garde-fous.** Chaque ID ajouté doit être libre dans les fichiers de base, sinon la génération s'arrête (autre mod, ou
fichier déjà construit par cet outil). Aucun octet du jeu n'entre dans le dépôt : l'outil lit tes fichiers et écrit le
mod là où la cible le charge.

```mermaid
flowchart LR
    game["Ton jeu<br/>(CUSA03173)"] --> bb["bbport : ce qu'il a chargé<br/>last_run.log : couches générées,<br/>&lt;jeu&gt;-mods, mods actifs"]
    game --> sh["shadPS4 : ce qu'il charge<br/>jeu, mise à jour, &lt;jeu&gt;-mods"]
    bb --> patch["Clonage des lignes, évènement,<br/>textes, icône"]
    sh --> patch
    patch --> bbmod["bbport<br/>mods\RepairTool<br/>+ repair-tool.json"]
    patch --> shmod["shadPS4<br/>&lt;jeu&gt;-mods\dvdroot_ps4<br/>+ .repair-tool\repair-tool.json"]
```

## Prérequis

- **bbport** ou **shadPS4** (Windows), qui lance Bloodborne CUSA03173 en version 1.09. Sous bbport, **lancer le jeu une
  fois** avant la première installation : l'outil lit le `last_run.log` de bbport.
- Outil : ton propre dump de Bloodborne (le dossier qui contient `eboot.bin` et `dvdroot_ps4`), et Windows pour la
  release. Autres systèmes : compiler depuis les sources (voir [Développement](#développement)).
- **Une cible par jeu.** bbport charge aussi `<jeu>-mods` : installer pour shadPS4 sur le jeu que joue bbport rend le
  mod actif aussi sous bbport, et `install bbport` / `plan bbport` refusent alors tant que cette installation shadPS4
  est là (l'outil serait ajouté deux fois).
- **Testé en jeu : bbport seulement** (achat, réparation, icône). shadPS4 lit les mêmes fichiers du jeu, mais l'outil
  n'a pas encore été testé en jeu sous shadPS4 : les retours sont bienvenus
  ([issues](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/issues/new?template=bug_report.yml)).

## Installation

### Avec l'outil

1. Télécharger `bb-repair-tool-<version>-win-x64.zip` depuis la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) et
   l'extraire où tu veux — **pas** dans le dossier `mods` de bbport. Il contient `bb-repair-tool/` :
   `bb-repair-tool.exe`, `config/repair-tool.json`, `local.settings.example.json`, `LICENSE`, `README.txt`, et trois
   scripts par cible : `install-bbport.cmd`, `uninstall-bbport.cmd`, `plan-bbport.cmd`, `install-shadps4.cmd`,
   `uninstall-shadps4.cmd` et `plan-shadps4.cmd`.
2. Double-cliquer le script d'installation de ta cible.
   - **bbport** : `install-bbport.cmd` installe dans `<bbport>\mods\RepairTool`, avec un manifeste, `repair-tool.json`.
   - **shadPS4** : `install-shadps4.cmd` installe dans `<jeu>-mods\dvdroot_ps4\...` (voir
     [l'overlay de shadPS4](#loverlay-de-shadps4)), avec son registre dans `<jeu>-mods\.repair-tool\repair-tool.json`.
3. Relancer le jeu. bbport active de lui-même un nouveau dossier de mod (page « Mods & patches » du launcher) ; placer
   **RepairTool en dernier** si tu utilises d'autres mods. shadPS4 n'a rien de plus à faire.

Les `.cmd` acceptent un dossier glissé dessus : pour bbport, son dossier (celui qui contient `Bloodborne.exe`) ; pour
shadPS4, le dossier du jeu qu'il lance (celui qui contient `eboot.bin`). Relancer l'installation après avoir ajouté ou
modifié un autre mod, ou modifié `config/repair-tool.json`.

**Trouver bbport.** Le dossier vient du premier de : `--bbport`, `bbportDir` de `local.settings.json` (copier
`local.settings.example.json`, à côté de l'exécutable), puis la détection — le dossier bbport est cherché au-dessus et à
côté du `game_dir` du launcher de bbport (`%APPDATA%\bbport-launcher\settings.json` ; seules ses clés de chemin sont
lues), puis au-dessus de l'outil (release extraite dans bbport). Un dossier bbport contient `Bloodborne.exe` et
`scripts\mods.py`. Rien trouvé, ou plusieurs candidats : l'outil s'arrête et demande le dossier.

**Trouver le jeu (bbport).** Le dump à lire : `--game`, sinon `gameDir` de `local.settings.json`, sinon le jeu du
launcher bbport, sinon `<bbport>\rom`.

**Trouver le jeu (shadPS4).** Le dossier du jeu que lance shadPS4, celui qui contient `eboot.bin` : `--game`, sinon
`shadps4GameDir` de `local.settings.json`, sinon le jeu trouvé parmi les dossiers de jeux de shadPS4
(`General.install_dirs` de `%APPDATA%\shadPS4\config.json`). Il n'est jamais déduit du launcher bbport ni de `gameDir`.
Rien trouvé, ou plusieurs candidats : l'outil s'arrête et dit où il a cherché. Un shadPS4 portable (`user` à côté de
son exécutable) ou plus ancien (réglages dans `config.toml`) n'est pas lu : passer le dossier à la place.

#### L'overlay de shadPS4

shadPS4 lit chaque fichier du jeu dans `<jeu>-mods` d'abord, puis `<jeu>-UPDATE` (ou `-patch`), puis le jeu. Ce dossier
est **un overlay commun à tous les mods** : l'outil y écrit fichier par fichier au lieu d'y posséder un dossier.

- **Construit sur ce que shadPS4 charge** : jeu < mise à jour < fichiers d'autres mods déjà dans `-mods`. Quand le
  fichier d'un autre mod s'y trouve, l'outil construit par-dessus (ils se cumulent), en garde une copie dans
  `<jeu>-mods\.repair-tool\base` et la remet en place à la désinstallation.
- **Registre** : `<jeu>-mods\.repair-tool\repair-tool.json`, avec l'empreinte de chaque fichier écrit. Si un fichier
  que l'outil a écrit a été remplacé depuis (par un autre mod), `install` et `uninstall` refusent et ne changent rien.
- **Désinstallation** : ne retire que les fichiers de l'outil, remet en place les copies gardées et supprime les
  dossiers laissés vides.
- **Pas d'ordre** : shadPS4 n'a pas de page « Mods & patches », rien à placer en dernier. Relancer l'installation après
  avoir ajouté ou modifié un autre mod.

> Les messages de la console sont en français. Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé.
> Il est compilé depuis ce dépôt par GitHub Actions et ne se connecte jamais à internet. Pour vérifier qu'un
> téléchargement est bien ce build : [Verify a release](../SECURITY.md#verify-a-release) (en anglais).

### Prêt à l'emploi

Deux fichiers, `bb-repair-tool-<version>-ready-1.09.zip` (répare l'arme tenue en main) et
`bb-repair-tool-<version>-ready-both-1.09.zip` (répare les deux armes de main droite), sont dans chaque release GitHub, à
côté de l'outil, et ce sont les seuls fichiers de la page Nexus Mods (le premier comme fichier principal, le second
comme fichier facultatif) : l'analyse antivirus de Nexus a mis en quarantaine l'exécutable de l'outil pour un autre mod
du même auteur, donc l'outil n'est que sur GitHub. N'installer **qu'un seul** des deux : ils s'extraient dans le même
dossier `mods\RepairTool` (bbport) ou sur les mêmes fichiers de `<jeu>-mods` (shadPS4), donc le second remplace le
premier. Ils remplacent les mêmes 26 fichiers du jeu et diffèrent par les textes de l'objet, l'évènement et l'effet de
réparation (voir [Principe](#principe)) ; chaque archive compte 28 entrées : les 26 fichiers,
`repair-tool.json` et `README.txt`.
L'archive contient un dossier, `RepairTool`, et aucun exécutable : `dvdroot_ps4/...` (26 fichiers du jeu :
`param/gameparam/gameparam.parambnd.dcx`, `event/common.emevd.dcx`, `msg/<langue>/item.msgbnd.dcx` pour 22 langues, et
les 2 fichiers de menu `menu/menu_knowledge_00184.tpf.dcx` et `menu/common.tpf.dcx`),
`repair-tool.json` (le manifeste de l'outil, sans chemin local) et un README. Il est construit depuis la version 1.09
seule, avec les réglages tels que livrés (6 balles, icône de la Poudre de réparation ; `repair` vaut `"held"`, ou
`"both"` pour le second fichier), sur le poste du mainteneur par `release/ready.ps1`.

- **bbport** : l'extraire dans le dossier `mods` de bbport pour obtenir `mods\RepairTool\dvdroot_ps4`. L'outil
  reconnaît le manifeste : `install bbport` remplace ce dossier et `uninstall bbport` le retire.
- **shadPS4** : copier `RepairTool\dvdroot_ps4` dans `<jeu>-mods` pour obtenir `<jeu>-mods\dvdroot_ps4`, le dossier
  voisin du dossier du jeu (pour un jeu dans `D:\Jeux\CUSA03173` : `D:\Jeux\CUSA03173-mods`), **et** copier
  `RepairTool\repair-tool.json` dans `<jeu>-mods\.repair-tool\` (créer ce dossier). Avec ce manifeste, l'outil
  traite les fichiers comme sa propre installation shadPS4 : `plan shadps4` la signale comme installée et à remplacer,
  `install shadps4` la remplace, et `uninstall shadps4` retire ses 26 fichiers, le dossier `.repair-tool` et les
  dossiers laissés vides, sans toucher aux fichiers des autres mods. Vérifié sur un jeu de travail.

Puis relancer le jeu. Il remplace les fichiers ci-dessus en entier : impossible de le combiner avec un autre mod qui
remplace les mêmes (par exemple le fichier prêt à l'emploi d'Auto-refill from Storage, qui remplace `gameparam`, ou un mod d'icônes de menu, puisqu'il remplace `menu/common.tpf.dcx`).
Prendre alors l'outil : il cumule. Sous shadPS4, la copie écrase les mêmes fichiers d'un autre mod dans `-mods` : ils
sont perdus, pas conservés. Avec d'autres mods, utiliser l'outil, qui construit par-dessus et les remet en place à la
désinstallation. Sans l'outil, supprimer les fichiers copiés et `<jeu>-mods\.repair-tool`. Une seule cible par jeu :
bbport charge aussi le `<jeu>-mods` de shadPS4.

### Désinstallation

1. **Vendre ou jeter toutes les Poudres de réparation**, portées et au stockage : sans le mod, le jeu ne connaît plus
   l'objet.
2. Double-cliquer le script de désinstallation de ta cible.
   - **bbport** : `uninstall-bbport.cmd` supprime `mods\RepairTool`, et seulement si le dossier porte le manifeste de
     l'outil (sinon il s'arrête sans rien supprimer). Pour le fichier prêt à l'emploi, supprimer le dossier revient au
     même.
   - **shadPS4** : `uninstall-shadps4.cmd` retire les fichiers de l'outil de `<jeu>-mods` (voir
     [l'overlay de shadPS4](#loverlay-de-shadps4)). Il fait de même pour le fichier prêt à l'emploi copié avec son
     manifeste ; sans l'outil, supprimer les fichiers copiés et `<jeu>-mods\.repair-tool`.
3. Relancer le jeu.

Les sauvegardes ne sont pas touchées par l'outil.

## Ligne de commande

Les `.cmd` sont des raccourcis de `bb-repair-tool.exe` :

```sh
bb-repair-tool plan      <bbport|shadps4> [--bbport <dossier>] [--game <dossier>] [--config <fichier>]   # réglages, dossiers trouvés, couches, base de chaque fichier
bb-repair-tool install   <bbport|shadps4> [--bbport <dossier>] [--game <dossier>] [--config <fichier>]   # construit puis installe : mods\RepairTool ou <jeu>-mods
bb-repair-tool uninstall <bbport|shadps4> [--bbport <dossier>] [--game <dossier>]
bb-repair-tool build     --game <dossier> --out <dossier> [--config <fichier>]                          # construit depuis le jeu seul (sans autre couche) dans <out>\RepairTool
bb-repair-tool --version
```

- `--bbport` : le dossier de bbport (voir [Trouver bbport](#avec-loutil)). Pour bbport seulement : une erreur avec
  `shadps4`.
- `--game` : pour bbport, le dump à lire ; pour shadPS4, le dossier du jeu qu'il lance (celui qui contient
  `eboot.bin`). Valeurs par défaut dans [Trouver le jeu](#avec-loutil).
- `--config` : le fichier de réglages ; par défaut `config\repair-tool.json` à côté de l'exécutable. Sans le fichier,
  les réglages par défaut s'appliquent.
- `plan` affiche les réglages, les dossiers trouvés, les couches dans l'ordre de chargement, et pour chaque fichier que
  le mod écrirait, la couche sur laquelle il est construit. Sous bbport, il liste aussi les couches du dernier
  lancement dont le dossier a disparu ; sous shadPS4, il dit si l'outil est installé. Rien n'est écrit.
- `install bbport` prévient quand une couche chargée après RepairTool remplace l'un de ses fichiers. `install shadps4`
  prévient quand il construit sur le fichier d'un autre mod, et quand bbport joue le même jeu (il charge aussi
  `<jeu>-mods`).
- `build` sert à une construction hors de bbport et de shadPS4 (le fichier prêt à l'emploi se fait ainsi).

## Configuration

Éditer [`config/repair-tool.json`](../config/repair-tool.json) (commentaires acceptés), puis relancer l'installation.
L'outil le lit quand il génère le mod ; le jeu ne le lit jamais. Sans le fichier, ou sans une clé, la valeur par défaut
s'applique.

```json
{
  "bulletCost": 6,
  "repair": "held",
  "icon": "repair-powder.png"
}
```

- **`bulletCost`** : Balles de vif-argent consommées par usage, un entier de 4 à 6 (6 par défaut). Toute autre valeur
  arrête la génération avec une erreur. Le coût figure aussi dans les textes de l'objet.
- **`repair`** : les armes qu'un usage répare. `"held"` (défaut) : l'arme de main droite tenue en main. `"both"` : les
  deux armes de main droite, comme en 1.0.1. Les textes de l'objet le disent. Relancer l'installation
  (`install-bbport.cmd` / `install-shadps4.cmd`) après l'avoir changé.
- **`icon`** : une image PNG, chemin relatif au fichier de réglages ; `null` ou absent garde l'icône de la Carapace de
  fantasme vide. La release livre `config/repair-powder.png` (la Poudre de réparation de Dark Souls III) et le fichier
  livré la nomme : remplace ce fichier ou pointe `icon` vers un autre PNG. Si le fichier que nomme `icon` est absent,
  l'outil prévient et garde l'icône de la Carapace. L'image est cadrée et
  ajustée aux tailles d'icônes du jeu.
- **Erreurs** : un JSON cassé, ou une valeur hors limites, arrêtent la génération ; les valeurs par défaut ne
  remplacent jamais en silence un fichier que tu as écrit.

### `local.settings.json`

À côté de l'exécutable (depuis un clone : à côté de celui compilé, dans `bin`), facultatif, propre à la machine ; copier
`local.settings.example.json` :

| Clé | Rôle |
|---|---|
| `bbportDir` | le dossier de bbport, à la place de la détection |
| `gameDir` | bbport : le jeu à lire, à la place de celui du launcher |
| `shadps4GameDir` | shadPS4 : le dossier du jeu qu'il lance (contient `eboot.bin`), à la place de la détection |

## Compatibilité

- **Cumul, bbport.** L'outil construit par-dessus ce que bbport a chargé à son dernier lancement (`last_run.log`) : le
  jeu, les couches générées de bbport, `<jeu>-mods`, puis les mods actifs dans leur ordre. Un autre mod qui modifie
  `gameparam`, les évènements communs ou les textes d'objets est donc conservé. Deux conditions : **RepairTool est
  chargé en dernier** dans « Mods & patches » (l'outil prévient sinon), et tu **relances l'installation** après avoir
  ajouté ou modifié un autre mod.
- **Cumul, shadPS4.** L'outil construit sur ce que shadPS4 charge : le jeu, sa mise à jour, puis les fichiers que
  d'autres mods ont déjà mis dans `<jeu>-mods` (gardés et remis en place à la désinstallation, voir
  [l'overlay de shadPS4](#loverlay-de-shadps4)). **Relancer l'installation** après avoir ajouté ou modifié un autre
  mod. Un fichier de l'outil remplacé depuis par un autre mod fait refuser `install` et `uninstall`, sans rien changer.
- **bbport et shadPS4 sur un même jeu.** bbport charge aussi `<jeu>-mods`. Un mod installé pour shadPS4 sur le jeu que
  joue bbport est donc actif aussi sous bbport (l'outil prévient, et seul `uninstall shadps4` le retire), et
  `install bbport` / `plan bbport` refusent tant qu'il est là. Choisir une cible par jeu.
- **Couche disparue.** Une couche du dernier lancement de bbport dont le dossier n'existe plus est ignorée, avec un
  avertissement.
- **Dossier en travers.** Si `mods\RepairTool` existe sans le manifeste de l'outil, l'installation s'arrête : le
  renommer d'abord.
- **Fichier prêt à l'emploi.** Remplacement de fichiers entiers : pas de cumul avec un mod qui remplace les mêmes (voir
  [Installation](#prêt-à-lemploi)).
- **En ligne.** Seuls des fichiers de jeu locaux changent, rien n'est envoyé au serveur. Pas de patch de
  l'exécutable : bbport désactive ces patchs en ligne, pas les fichiers de mods, donc le jeu en ligne reste possible
  sous bbport. Rien n'est affirmé pour shadPS4.
- **Sauvegardes.** Non touchées par l'outil. Retirer les Poudres de réparation avant de désinstaller.

## Tester en jeu

1. Lancer le jeu sous bbport ou shadPS4, aller au Rêve du chasseur et regarder la liste des Messagers du bain : **Poudre de
   réparation** (Repair Powder dans les autres langues) à 3000 échos. L'acheter et la mettre dans un emplacement
   d'objet rapide.
2. Prendre une arme de main droite usée (deux, pour `repair: "both"`), et garder au moins 6 Balles de vif-argent (ou le coût que tu as réglé).
3. Utiliser l'outil.
4. Attendu : un halo d'environ 2 secondes sur l'arme, la solidité rendue à l'arme tenue en main (et à elle seule ;
   avec `repair: "both"`, aux **deux** armes de main droite), et les balles diminuées du coût réglé.

Fait sous bbport (achat, réparation, icône). Pas encore fait sous shadPS4 : si tu le lances là, partage le résultat.

## Développement

SDK .NET 10 ou plus récent, et le sous-module des formats : cloner avec `--recurse-submodules` (ou
`git submodule update --init`).

```sh
dotnet build BloodborneRepairTool.slnx   # les warnings sont des erreurs
dotnet test BloodborneRepairTool.slnx    # les tests sur fichiers du jeu sont ignorés sans BB_GAME_DIR
dotnet run --project src/RepairTool -- plan bbport --bbport <bbport>
dotnet run --project src/RepairTool -- plan shadps4 --game <jeu>
```

Pour lancer les tests sur ton dump : `BB_GAME_DIR=<dossier du jeu> dotnet test BloodborneRepairTool.slnx`.

| Dossier | Contenu |
|---|---|
| `lib/bloodborne-formats` | Sous-module ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)) : lecture et écriture des formats du jeu. Une évolution de format s'y fait, avec son test à l'octet près sur les fichiers du jeu. |
| `src/RepairTool` | L'outil (`bb-repair-tool`) : patch, couches bbport et shadPS4, déploiement, ligne de commande. |
| `tests/RepairTool.Tests` | Tests unitaires. |
| `config/` | Le fichier de réglages livré avec l'outil. |
| `release/` | Assemblage de la release, fichiers livrés à côté de l'exécutable, mod prêt à l'emploi (`ready.ps1`, `ready/`) et publication sur Nexus Mods (`nexus/`, `nexus.json`). |
| `docs/` | Cette fiche, illustrations, page Nexus Mods. |

Une nouvelle `<Version>` de `Directory.Build.props` arrivée sur `main` est publiée par la CI en release GitHub (l'outil,
son SHA-256 et son attestation). Le mainteneur construit ensuite, sur son poste (la CI n'a pas les fichiers du jeu), les
fichiers prêts à l'emploi pour la version 1.09 avec `release/ready.ps1 -Upload` (les deux), qui les ajoute à cette
release et lance le workflow `Nexus Mods` : celui-ci envoie ces mêmes fichiers sur Nexus Mods. Voir
[CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Remerciements

Merci à la communauté du modding FromSoftware, dont les outils et la documentation (Smithbox, WitchyBND, DarkScript3,
Paramdex) cartographient ces formats. L'outil lit les définitions de params livrées avec le jeu lui-même (PARAMDEF) et
ne dépend d'aucune bibliothèque de modding tierce.

Icône de la Poudre de réparation tirée de Dark Souls III © FromSoftware / Bandai Namco Entertainment, via le Dark Souls Wiki (Fandom) ; elle ne relève pas de la licence MIT. Source : <https://static.wikia.nocookie.net/darksouls/images/0/0e/Repair_Powder_%28DSIII%29.png>.

## Mentions légales

Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Ce dépôt et l'archive de l'outil ne contiennent **aucun
fichier du jeu** : l'outil génère le mod sur ta machine depuis ta propre copie du jeu ; ils contiennent en revanche une
image d'un autre jeu de FromSoftware, l'icône de la Poudre de réparation (voir Remerciements). Les fichiers prêts à
l'emploi, dans les releases GitHub et sur Nexus Mods, sont le mod déjà construit pour la version 1.09 : des fichiers de
FromSoftware modifiés. Les fichiers que tu génères (`out/`, `*.dcx`) contiennent des données de FromSoftware : ne pas
les redistribuer.

Code sous [licence MIT](../LICENSE). Les illustrations de `docs/images` montrent des images du jeu © FromSoftware / Sony
Interactive Entertainment, via bloodborne-wiki.com, et le logo Bloodborne Legendary Run appartient à son projet : ni
les unes ni l'autre ne relèvent de la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
