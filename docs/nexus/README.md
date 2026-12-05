# Publication sur Nexus Mods

Page du mod : <https://www.nexusmods.com/bloodborne/mods/858>, publiée le 2026-12-02 avec la 1.0.1, envoyée à la main.
Ce fichier garde ce qui a été mis dans chaque champ du formulaire, et dit comment les versions suivantes partent
d'elles-mêmes. Tout le texte destiné aux joueurs est dans ce dossier.

**Deux fichiers sur Nexus, le mod déjà construit pour la 1.09 dans ses deux réglages `repair`** : `ready` (fichier
principal, un usage répare l'arme tenue en main) et `ready-both` (fichier optionnel, un usage répare les deux armes de
main droite, comme la 1.0.1). Nexus n'accueille aucun exécutable : l'analyse
antivirus de Nexus a mis en quarantaine l'archive de l'outil (un `.exe`) d'un autre mod du même auteur (Auto-refill
from Storage, <https://www.nexusmods.com/bloodborne/mods/856>, VirusTotal 0/58) ; seul le support de Nexus peut lever
cette quarantaine, et cette page n'offre plus que son mod construit. L'outil (`bb-repair-tool-<version>-win-x64.zip`)
n'est distribué que sur les
[releases GitHub](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest), avec son
SHA-256 et son attestation de provenance (`gh attestation verify`). Chaque release GitHub porte aussi les deux
fichiers prêts à l'emploi, identiques à l'octet à ceux de Nexus : ils se construisent sur le poste du mainteneur, qui a
le jeu, s'ajoutent à la release GitHub, et le workflow `Nexus Mods` (`.github/workflows/nexus.yml`) les envoie de là
sur Nexus.

> Les noms de champs, catégories et tags du formulaire « Add a mod » sont indicatifs : reprendre ceux que propose le
> formulaire, et prévisualiser la description dans l'éditeur Nexus avant de publier (balises BBCode `[line]`,
> `[spoiler]`, `[size]`).

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Short description* (limite : 350 caractères) |
| `description.bbcode` | *Full description* (bouton *View source* de l'éditeur, puis coller) |
| `ready-description.txt` | Description du fichier principal `ready` (255 caractères au plus) |
| `ready-both-description.txt` | Description du fichier optionnel `ready-both` (255 caractères au plus) |
| `../../CHANGELOG.md` | *Changelogs* (section de la version) |
| `../images/*.png` | *Images* (1920 × 1080, 16:9) |

## Avant de publier

1. **Dépôt GitHub public** et poussé : la description affiche les images par leur URL
   `raw.githubusercontent.com/.../main/docs/images/*.png` et renvoie vers le dépôt. Si le dépôt porte un autre nom que
   `LINDECKER-Charles/bloodborne-mod-auto-repair-weapon`, remplacer l'URL partout
   (`git grep -l LINDECKER-Charles/bloodborne-mod-auto-repair-weapon`).
2. **Release GitHub** : `<Version>` 1.0.1 arrivée sur `main` → le job `release` du workflow `CI` publie
   `bb-repair-tool-1.0.1-win-x64.zip`, son `.sha256` et son attestation sous le tag `v1.0.1`. Le fichier de Nexus se
   construit à partir de **cette release**.
3. **Construire le fichier prêt à l'emploi** depuis le poste et l'ajouter à la release (voir
   [Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)) :
   `.\release\ready.ps1 -Version 1.0.1 -Game <dossier du jeu dumpé> -Upload`. Pour la 1.0.1, c'est fait : la release
   porte déjà `bb-repair-tool-1.0.1-ready-1.09.zip` (la 1.0.1 n'a que ce fichier). Envoyer à Nexus ce
   même fichier (`gh release download v1.0.1 --pattern "*-ready-1.09.zip*" --dir artifacts`), pas une reconstruction :
   une archive reconstruite n'a pas les mêmes octets.
4. **Vérifier son contenu** : 28 entrées (26 fichiers du jeu, `repair-tool.json`, `README.txt`), séparateurs `/`,
   **aucun exécutable** (ni `.exe`, ni `.cmd`, ni `.dll`). Par exemple :

   ```sh
   unzip -l artifacts/bb-repair-tool-1.0.1-ready-1.09.zip
   ```

## Créer la page

Formulaire « Add a mod » sur la page du jeu :

| Champ | Valeur |
|---|---|
| Mod name | `Repair Tool` (le nom de l'objet en jeu, *Repair Powder*, figure dans le résumé et la description) |
| Brief overview | contenu de `summary.txt` |
| Category | *Gameplay* (sinon *Items* ou *Utilities*, selon les catégories proposées pour Bloodborne) |
| Language | English |
| Version | `1.0.1` |
| Author | ton pseudo Nexus |
| Description | contenu de `description.bbcode` (passer l'éditeur en BBCode avant de coller) |

Une fois la page créée et le fichier envoyé à la main ([Fichiers](#fichiers)), `release/nexus.json` porte `page`
(l'URL de la page), `modId` et le `fileId` du fichier `ready`. Sans eux (`null`), `python -m release.nexus check`
(lancé aussi par la CI, hors ligne) vérifie le reste (déclaration, noms, changelog) et `publish` refuse de partir.

## Fichiers

**Deux fichiers**, déclarés dans `release/nexus.json` : `ready` (catégorie *Main*, l'arme en main) et `ready-both`
(catégorie *Optional*, les deux armes de main droite). Le joueur n'en installe qu'un : ils vont dans le même dossier.
Pourquoi pas l'outil : voir le début de ce fichier. L'outil se télécharge sur GitHub : la description de la page renvoie
vers sa [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest).

Sur le formulaire d'envoi (Manage → Files), le nom d'un fichier tient en **50 caractères**, faits de lettres, chiffres,
espaces et `_ ' ( ) . -` : `python -m release.nexus check` refuse un `displayName` qui en sortirait. La version
proposée par défaut est `1` : toujours saisir celle de `Directory.Build.props`.

**Premier envoi du fichier `ready`, à la main** (*Add file*, 1.0.1) :

| Champ | Valeur |
|---|---|
| File | `artifacts/bb-repair-tool-1.0.1-ready-1.09.zip`, le fichier de la release GitHub `v1.0.1` |
| Display name | `Repair Tool 1.0.1 (game 1.09)` (`displayName` du fichier `ready`) |
| File category | Main |
| File version | `1.0.1`, saisie à la main (jamais `1`) |
| Description | contenu de `ready-description.txt` |
| Set as primary file for download | coché : le bouton *Manual* de la page donne ce fichier |
| Mod manager download | **désactivé** : l'installation se fait à la main (extraction pour bbport, copie pour shadPS4) |

Puis reporter `page`, `modId` et `fileId` dans `release/nexus.json` : `modId` (*Unique Mod ID*) et `fileId` (*File
ID*) sont les identifiants de l'onglet *Advanced* du fichier (Manage → Files → ⋮ → Advanced) ; `modId` n'est pas le
numéro de l'URL. Pour ce mod : page 858, `modId` `11630771438426`, `fileId` `8509605` (`ready`) et `8521524`
(`ready-both`). Vérifier avec `python -m release.nexus check --version <version>`.

**Premier envoi du fichier `ready-both`, par l'API** : fait le 2026-12-04 avec la 1.1.0. Le workflow l'a créé sur
Nexus, une seule fois, avec la clé de l'environnement `nexus-mods` :

```sh
gh workflow run nexus.yml --ref main -f version=1.1.0 -f create=ready-both
```

Il vérifie l'archive contre son SHA-256, refuse si un fichier de la page porte déjà ce nom (quelle que soit la
version) et l'envoie (catégorie *Optional*, téléchargement par gestionnaire de mods comme le fichier principal). L'API
de création renvoie deux identifiants (`id` 11630771441446, `game_scoped_id` 3878, le numéro du fichier dans le
code de la page) mais pas le *File ID* que prennent les versions : la relecture échoue (HTTP 404) et le job finit en
erreur, fichier créé. Le *File ID* se relève dans l'onglet *Advanced* du fichier (`8521524`) et se reporte dans
`"fileId"` de `ready-both` (`release/nexus.json`), par une PR : le push qui suit doit trouver la version déjà sur
Nexus. Ne jamais relancer `create` pour un fichier déjà créé. Pour un fichier futur, même commande avec sa clé ; à la
main, si besoin (`NEXUS_API_KEY` dans l'environnement) :
`python -m release.nexus create --file <clé> --version <version> --archive <archive>`.

## Images

Ordre de la galerie ; `cover.png` en image principale (vignette des listes, recadrée au centre) :

1. `cover.png` — vignette du mod : la Poudre de réparation au centre, des balles à l'objet à l'arme tenue en main,
   réparée.
2. `item.png` — la fiche de l'objet (icône, nom, textes) et sa ligne dans la boutique des Messagers du bain.
3. `how-it-works.png` — acheter, utiliser, réparer.
4. `banner.png` — titre et promesse.
5. `install.png` — les trois façons d'installer : « Ready to use » (GitHub ou Nexus Mods), « With the tool »
   (GitHub) et « With Legendary Run » (page Modding de l'application Windows).

Le bandeau d'en-tête de la page (*Header*, 1300 × 372) est `cover.png` recadré par le formulaire *Media* sur la
rangée balles, objet, arme, étiquettes comprises (x 5, y 334, 1910 × 546 sur la planche 1920 × 1080). Il ne suit pas
la galerie : le refaire quand `cover.png` change (la 1.1.0 et la 1.2.0 l'ont refait). Son menu n'offre que *Delete* :
le supprimer, puis envoyer l'image déjà recadrée à 1300 × 372, que le formulaire prend entière.

La galerie se range par identifiant d'image, donc par ordre d'envoi, et la première image sert de vignette. Plusieurs
images envoyées d'un coup partent en parallèle et reçoivent leurs identifiants dans le désordre : envoyer les images
**une à une**, dans l'ordre ci-dessus, et attendre chacune. Pour remplacer une image, envoyer d'abord les nouvelles,
puis retirer les anciennes ; une image gardée en tête de galerie le reste.

`legendary-run.png` n'entre **pas** dans la galerie : elle illustre la section *My other mods and projects* au bas de
la description (cliquable vers <https://bloodborne-legendary-run.com/en/download>).

Les planches montrent l'icône de la Poudre de réparation telle que l'outil la dessine en jeu (l'image `menu_knowledge_00184`
d'une construction avec l'image livrée) et ses vrais textes ; les captures et illustrations viennent de bloodborne-wiki.com.

Captures en jeu que tu peux ajouter plus tard, **réelles uniquement** (rien n'est simulé ici) : la boutique des
Messagers du bain avec la Poudre de réparation en vente, l'objet dans l'inventaire, le halo sur une arme. Masquer les
chemins personnels sur toute capture de fenêtre. Aucune capture sous shadPS4 n'existe : le mod n'y a pas été testé en
jeu, ne pas en simuler.

Les captures du jeu (© FromSoftware / SIE, via bloodborne-wiki.com) ne sont pas versionnées : liste et provenance dans
`../images/CREDITS.md`. Nexus exige le crédit des images tierces : il figure dans `description.bbcode` (section
*Source code and credits*).

## Requirements, permissions, tags

- **Off-site requirements** : bbport et shadPS4 (<https://github.com/shadps4-emu/shadPS4>), « l'un ou l'autre ». Le mod
  n'a été testé en jeu que sous bbport : la description le dit.
- **Permissions & credits** (le code est sous MIT) :
  - upload ailleurs, modification, conversion, réutilisation du code : autorisés avec crédit ;
  - à préciser dans *Credits* : « Ne pas réuploader le fichier prêt à l'emploi ni les fichiers générés (`.dcx`) : ils
    contiennent des données de FromSoftware ».
  - Crédits : communauté du modding FromSoftware (Smithbox, WitchyBND, DarkScript3, Paramdex) ; images © FromSoftware /
    SIE via bloodborne-wiki.com et icônes du menu du jeu ; lien vers le dépôt GitHub
    (<https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon>) : Nexus exige les crédits et le lien
    vers les sources dans la description, c'est déjà le cas.
- **Tags** : *Gameplay*, *Quality of Life* (Bloodborne n'a ni *Items* ni *Weapons*).

## Configuration GitHub

Le workflow `Nexus Mods` ne part que de `main` et seulement si :

- l'environnement `nexus-mods` existe, ouvert à la seule branche `main` (sans relecteur requis : une approbation en
  attente bloquerait l'envoi) ;
- il porte le secret `NEXUS_API_KEY`, la clé d'API Nexus, tirée du coffre du mainteneur
  (`Bloodborne-Legendary-Run/.env.nexus`) : `gh secret set -f <fichier> --env nexus-mods`, jamais en clair dans une
  commande ;
- la variable de dépôt `NEXUS_PUBLISH` vaut `true` : la passer à autre chose coupe l'envoi sans toucher au code.

## Versions suivantes

1. Nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main` : la CI vérifie hors ligne la
   déclaration et le changelog (`python -m release.nexus check`), construit, teste et publie la release GitHub
   (l'outil, son SHA-256, son attestation), puis appelle le workflow `Nexus Mods`, qui constate que la release ne
   porte pas encore les fichiers prêts à l'emploi et n'envoie rien.
2. Une fois la release GitHub `v<version>` publiée, construire les fichiers prêts à l'emploi et les ajouter à la
   release ([Construire](#construire)) : elle porte alors trois archives, l'outil et les deux fichiers prêts à
   l'emploi.
3. `ready.ps1 -Upload` lance alors le workflow `Nexus Mods` sur `main`. Pour chaque fichier déclaré avec son `fileId`,
   il télécharge l'archive de la release, la vérifie contre le SHA-256 publié à côté, puis la publie :
   `python -m release.nexus publish --file <fichier> --version <version> --archive <archive>`, avec la clé de
   l'environnement `nexus-mods`. À la main, si besoin : `gh workflow run nexus.yml --ref main -f version=<version>`.
   Chaque push sur `main` le relance aussi, pour une version qui n'aurait pas abouti.

   `--file` vaut `ready` par défaut. Le publieur envoie l'archive en plusieurs parties (adresses présignées, la clé
   d'API n'y part jamais), attend qu'elle soit disponible, passe la version précédente aux archives, met à jour la
   version du mod, relit le fichier (il doit peser exactement l'archive), ajoute les puces du `CHANGELOG.md` comme
   changelog Nexus (une fois par version : le second fichier le trouve déjà) et dit l'état de l'analyse antivirus.
   Une version déjà présente sur Nexus ne repart pas. Seul le fichier principal met à jour la version du mod.

Limites : republier sous la même version ne rafraîchit pas Nexus (relever `<Version>`) ; la description de la page, son
résumé et ses images ne sont pas gérés (seuls le fichier et son changelog suivent) ; une version éditée à la main sur
Nexus garde la forme exacte de `Directory.Build.props` (`1.0.0`, pas `1`). Une quarantaine éventuelle est un
avertissement, pas un échec : Nexus n'en donne pas la cause et seul son support la lève. Le code (`release/nexus/`)
n'emploie que la bibliothèque standard de Python.

## Fichier prêt à l'emploi

Le mod déjà construit pour Bloodborne 1.09 (CUSA03173), avec les réglages de la release tels que livrés (6 balles,
icône de la Poudre de réparation), une fois par réglage `repair` : `held` donne le fichier `ready` de
`release/nexus.json` (`bb-repair-tool-<version>-ready-1.09.zip`), `both` le fichier `ready-both`
(`bb-repair-tool-<version>-ready-both-1.09.zip`). Chacun
contient des fichiers du jeu modifiés : la CI n'a pas de fichiers du jeu, et l'archive ne va jamais dans git. Elle va,
identique à l'octet, dans la release GitHub `v<version>` (à côté de l'outil) et sur Nexus.

### Construire

Une fois la release GitHub `v<version>` publiée par la CI :

```powershell
.\release\ready.ps1 -Version <version> -Game <dossier du jeu dumpé> -Upload
```

Le script télécharge l'outil de la release, vérifie son attestation, construit le mod depuis le jeu seul (commande
`build`, sans couches bbport) avec les réglages livrés (dont `repair` : `held`, qu'il vérifie), une fois par fichier
déclaré, `repair` changé seul pour `ready-both`, et refuse toute source qui n'est pas l'un des 26 fichiers de la 1.09
listés dans `release/ready/sources-1.09.json`. Il produit les deux archives dans `artifacts/`, chacune avec son
`.sha256`, et avec `-Upload` les ajoute à la release `v<version>`. Un fichier publié n'est jamais remplacé : une
archive que la release porte déjà n'est pas reconstruite, et le script s'arrête si elle les porte toutes. Sans
`-Upload`, il affiche la commande `gh release upload` à lancer après avoir vérifié les archives. Contenu de chacune :

| Contenu | Rôle |
|---|---|
| `RepairTool/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx` | Les params (objet, effets, boutique) |
| `RepairTool/dvdroot_ps4/event/common.emevd.dcx` | Les événements communs |
| `RepairTool/dvdroot_ps4/menu/menu_knowledge_00184.tpf.dcx` | L'image 400×400 de l'objet (détail et emplacement d'objet rapide) |
| `RepairTool/dvdroot_ps4/menu/common.tpf.dcx` | L'atlas du menu, case 184 (listes d'inventaire et de boutique) : il ne se cumule pas avec un autre mod d'icônes de menu |
| `RepairTool/dvdroot_ps4/msg/<langue>/item.msgbnd.dcx` | Les textes de l'objet, 22 langues (26 fichiers du jeu au total) |
| `RepairTool/repair-tool.json` | Le manifeste de l'outil, sans chemin local : `install` et `uninstall` (bbport et shadPS4) reconnaissent ce mod et peuvent le remplacer ou le retirer. Sous shadPS4, à copier dans `<jeu>-mods\.repair-tool\` |
| `RepairTool/README.txt` | Installation, désinstallation, compatibilité (anglais et français) : `release/ready/README.txt`, rempli pour la variante |

Aucun exécutable. Elle n'a pas d'attestation propre (`gh attestation verify` ne s'y applique pas) : seul l'outil
qui la construit en a une ; son SHA-256 l'accompagne dans la release.

### Installer le fichier (rappel)

Un seul des deux fichiers : ils occupent le même dossier, le second remplace le premier.

- **bbport** : extraire dans le dossier `mods` de bbport → `mods\RepairTool\dvdroot_ps4`, relancer le jeu.
  Sans l'outil, supprimer `mods\RepairTool`.
- **shadPS4** : copier `RepairTool\dvdroot_ps4` dans `<jeu>-mods` (→ `<jeu>-mods\dvdroot_ps4`, à côté du dossier du jeu,
  par exemple `D:\Games\CUSA03173-mods`) **et** `RepairTool\repair-tool.json` dans `<jeu>-mods\.repair-tool\`. L'outil
  reconnaît alors l'installation (`plan-shadps4.cmd`, `install-shadps4.cmd`, `uninstall-shadps4.cmd`).
- Une seule cible par jeu (bbport charge aussi le `-mods` de shadPS4). Avant de désinstaller, vendre ou jeter toute
  Poudre de réparation. Testé en jeu sous bbport seulement.
