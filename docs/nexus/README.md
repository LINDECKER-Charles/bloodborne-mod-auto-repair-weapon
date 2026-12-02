# Publication sur Nexus Mods

Page du jeu : <https://www.nexusmods.com/bloodborne>. **La page de ce mod n'existe pas encore** : ce fichier dit quoi
mettre dans chaque champ du formulaire pour la créer, puis comment brancher la publication automatique. Tout le texte
destiné aux joueurs est prêt dans ce dossier.

> Les noms de champs, catégories et tags du formulaire « Add a mod » sont indicatifs : reprendre ceux que propose le
> formulaire, et prévisualiser la description dans l'éditeur Nexus avant de publier (balises BBCode `[line]`,
> `[spoiler]`, `[size]`).

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Short description* (limite : 350 caractères) |
| `description.bbcode` | *Full description* (bouton *View source* de l'éditeur, puis coller) |
| `file-description.txt` | Description du fichier de l'outil (limite de l'API : 255 caractères) |
| `ready-description.txt` | Description du fichier prêt à l'emploi (255 caractères au plus) |
| `../../CHANGELOG.md` | *Changelogs* (section de la version) |
| `../images/*.png` | *Images* (1920 × 1080, 16:9) |

## Avant de publier

1. **Dépôt GitHub public** et poussé : la description affiche les images par leur URL
   `raw.githubusercontent.com/.../main/docs/images/*.png` et renvoie vers le dépôt. Si le dépôt porte un autre nom que
   `LINDECKER-Charles/bloodborne-mod-auto-repair-weapon`, remplacer l'URL partout
   (`git grep -l LINDECKER-Charles/bloodborne-mod-auto-repair-weapon`).
2. **Release GitHub** : `<Version>` 1.0.0 arrivée sur `main` → le job `release` du workflow `CI` publie
   `bb-repair-tool-1.0.0-win-x64.zip` et son `.sha256` sous le tag `v1.0.0`. Le fichier envoyé sur Nexus est **ce zip,
   tel quel**.
3. Vérifier le zip : il ne contient que l'exécutable, `config/`, `local.settings.example.json`, `LICENSE`, `README.txt`
   et les six `.cmd` (`install-bbport.cmd`, `uninstall-bbport.cmd`, `plan-bbport.cmd`, `install-shadps4.cmd`,
   `uninstall-shadps4.cmd`, `plan-shadps4.cmd`). Jamais de `.dcx` : le mod déjà
   construit est un fichier à part, le [fichier prêt à l'emploi](#fichier-prêt-à-lemploi).

## Créer la page

Formulaire « Add a mod » sur la page du jeu :

| Champ | Valeur |
|---|---|
| Mod name | `Repair Tool` (le nom de l'objet en jeu, *Repair Powder*, figure dans le résumé et la description) |
| Brief overview | contenu de `summary.txt` |
| Category | *Gameplay* (sinon *Items* ou *Utilities*, selon les catégories proposées pour Bloodborne) |
| Language | English |
| Version | `1.0.0` |
| Author | ton pseudo Nexus |
| Description | contenu de `description.bbcode` (passer l'éditeur en BBCode avant de coller) |

Une fois la page créée et les fichiers envoyés à la main ([Fichiers](#fichiers)), reporter dans `release/nexus.json` :
`page` (l'URL de la page), `modId` et le `fileId` de chaque fichier (`tool`, `ready`). Ils valent `null` tant que la
page n'existe pas : `python -m release.nexus check` vérifie alors le reste (déclaration, noms, changelog) et `publish`
refuse de partir. Puis [activer la publication](#activer).

## Fichiers

Deux fichiers principaux : l'outil, et le mod déjà construit pour la 1.09, la forme de distribution habituelle des mods
Bloodborne. Le fichier de l'outil est un exécutable : il peut rester en quarantaine à l'analyse antivirus de Nexus,
ce qui est arrivé aux autres projets de Bloodborne Legendary Run, et seul le support de Nexus la lève ; le fichier prêt à l'emploi ne contient aucun exécutable. Choisir comme fichier principal (bouton
*Manual*) celui qui est disponible aussitôt, le prêt à l'emploi.

Sur le formulaire d'envoi (Manage → Files), le nom d'un fichier tient en **50 caractères**, faits de lettres, chiffres,
espaces et `_ ' ( ) . -` : `python -m release.nexus check` refuse un `displayName` qui en sortirait. La version
proposée par défaut est `1` : toujours saisir celle de `Directory.Build.props`.

**Outil** (envoyé à la main la première fois, puis publié par la CI) :

| Champ | Valeur |
|---|---|
| File | `bb-repair-tool-1.0.0-win-x64.zip` (release GitHub) |
| File name | `bb-repair-tool 1.0.0 (Windows)` |
| Version | `1.0.0` |
| Category | Main Files |
| Description | contenu de `file-description.txt` |
| Mod manager download | **désactivé** : c'est un outil à extraire n'importe où ; un gestionnaire de mods l'installerait comme un mod |

**Prêt à l'emploi** (déposé à la main ; voir [Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)) :

| Champ | Valeur |
|---|---|
| File | `artifacts/bb-repair-tool-1.0.0-ready-1.09.zip` (`release/ready.ps1`) |
| Upload type | *Add as new file* (*Update existing file* remplacerait l'outil) |
| File category | Main |
| Display name | `Ready to use 1.0.0 (game 1.09)` (`displayName` du fichier `ready`) |
| File version | `1.0.0` ; *Update mod version to match this file's version* décoché |
| Description | contenu de `ready-description.txt` |
| Set as primary file for download | coché : le bouton *Manual* de la page donne ce fichier |

## Images

Ordre conseillé ; `cover.png` en image principale (vignette des listes, recadrée au centre) :

1. `cover.png` — vignette du mod.
2. `banner.png` — titre et promesse.
3. `how-it-works.png` — acheter, utiliser, réparer.
4. `install.png` — installation.

Emplacements à compléter avec **tes propres captures en jeu** (rien n'est simulé ici) : la liste des Messagers du bain
avec la Poudre de réparation, l'objet dans l'inventaire (icône), une arme avant/après usage, la page « Mods & patches »
de bbport avec `RepairTool` en dernier, la fenêtre de `install-bbport.cmd` (ou `install-shadps4.cmd`) après
installation (masquer les chemins personnels). Aucune capture sous shadPS4 n'existe encore : le mod n'y a pas été testé
en jeu, ne pas en simuler.

Les captures du jeu (© FromSoftware / SIE, via bloodborne-wiki.com) ne sont pas versionnées : liste et provenance dans
`../images/CREDITS.md`. Nexus exige le crédit des images tierces : il figure dans `description.bbcode` (section
*Source code and credits*).

## Requirements, permissions, tags

- **Off-site requirements** : bbport (lien de la page du port que tu utilises) ou shadPS4 (lien de son dépôt). Le
  mod n'a été testé en jeu que sous bbport : la description le dit.
- **Permissions & credits** (le code est sous MIT) :
  - upload ailleurs, modification, conversion, réutilisation du code : autorisés avec crédit ; les images du jeu
    présentes sur les planches ne sont pas à nous (© FromSoftware / SIE) ;
  - à préciser dans *Credits* : « Ne pas réuploader le fichier prêt à l'emploi ni les fichiers générés (`.dcx`) : ils
    contiennent des données de FromSoftware ».
  - Crédits : communauté du modding FromSoftware (Smithbox, WitchyBND, DarkScript3, Paramdex), images du jeu
    © FromSoftware / SIE via bloodborne-wiki.com, lien vers le dépôt GitHub (Nexus exige les crédits et le lien vers
    les sources dans la description : c'est déjà le cas).
- **Tags** : *Gameplay*, *Items*, *Tools*, *Patchers* — selon ceux que Nexus propose pour le jeu.

## Après publication

- Les README mentionnent que le fichier prêt à l'emploi sera publié sur Nexus Mods, sans lien : une fois la page
  créée, ajouter le bouton *Ready to use* / *Prêt à l'emploi* et le lien dans les sections *Install* / *Installation*
  des README et de `docs/TECHNICAL*.md`.
- Mise à jour : nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main`. La CI publie la
  release GitHub puis ajoute l'outil sur Nexus (section suivante) ; le fichier prêt à l'emploi se construit et
  s'envoie ensuite depuis le poste ([Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)).

## Publication automatique

Le job **Nexus Mods** (`nexus`) de `.github/workflows/ci.yml` suit le job `release` sur chaque push sur `main` et ajoute
la version de `Directory.Build.props` au fichier `tool` déclaré dans `release/nexus.json`. Tant que `page`, `modId` et
les `fileId` valent `null`, `check` passe mais `publish` refuse : rien ne part.

### Ce qui part

| Champ Nexus | Valeur |
|---|---|
| Archive | L'asset `bb-repair-tool-<version>-win-x64.zip` de la release GitHub `v<version>`, à l'octet près, après `gh attestation verify` : l'attestation de `SECURITY.md` vaut aussi pour la copie Nexus. Jamais l'artefact du run : un push ultérieur reconstruit d'autres octets. |
| `version` | La version seule (`1.2.0`) : la clé qui dit si elle est déjà sur Nexus |
| `name` | `displayName` du fichier `tool` de `release/nexus.json` : `bb-repair-tool {version} (Windows)` |
| `description` | Le fichier que nomme sa `description` (`file-description.txt`), 255 caractères au plus |
| `file_category` | `main` |
| `archive_existing_file` | `true` : la version précédente passe aux archives |
| `update_mod_version` | `true` : la version affichée par la page suit |
| `allow_mod_manager_download` | Repris de la dernière version déposée (désactivé) |

Le changelog Nexus reprend une ligne par puce de `CHANGELOG.md` (titres et paragraphes exclus, Markdown réduit au
texte) pour chaque version parue depuis la plus haute version X.Y.Z du fichier Nexus, la plus récente d'abord ; faute
d'une telle version, celle envoyée seule. Il ne s'ajoute qu'à une version qui n'en a pas encore : l'API ne fait
qu'ajouter.

### Le job

1. Lit les versions du fichier. Si la version y est déjà (reprise, push ultérieur, envoi à la main), rien ne part.
2. Sinon envoie l'archive en plusieurs parties (adresses présignées, la clé d'API n'y part jamais), attend qu'elle soit
   disponible (dix minutes au plus), crée la version puis la relit : elle doit peser exactement l'archive.
3. Ajoute le changelog s'il manque.
4. Dit l'état de l'analyse antivirus. Une **quarantaine** est un avertissement, pas un échec : Nexus n'en donne pas la
   cause, et seul son support la lève. La version précédente passant aux archives, le fichier de l'outil n'offre alors
   qu'une version en quarantaine jusqu'à la levée.

Le job est idempotent : un échec se rattrape au push suivant sur `main`, ou en relançant le job. Chaque PR vérifie hors
ligne la fiche, le nom et le changelog de sa version (`python -m release.nexus check`) : une version que Nexus
refuserait échoue avant `main`. Le code (`release/nexus/`) n'emploie que la bibliothèque standard de Python.

### Activer

À faire une fois la page créée et les deux fichiers envoyés à la main. `modId` et `fileId` de `release/nexus.json` sont
les identifiants de l'onglet *Advanced* du fichier (Manage → Files → ⋮ → Advanced) ; `modId` n'est pas le numéro de
l'URL.

1. Renseigner `release/nexus.json` : `page`, `modId`, et le `fileId` des fichiers `tool` et `ready`, puis vérifier avec
   `python -m release.nexus check --version <version>`.
2. Environnement GitHub `nexus-mods`, réservé à la branche `main`, sans relecteurs requis (une approbation en attente
   bloquerait la publication).
3. Secret `NEXUS_API_KEY` de cet environnement : la clé d'API personnelle du compte qui gère la page (réglages du
   compte Nexus), passée sur l'entrée standard, jamais en argument :
   `gh secret set NEXUS_API_KEY --env nexus-mods --repo LINDECKER-Charles/bloodborne-mod-auto-repair-weapon`.
4. Variable de dépôt `NEXUS_PUBLISH=true`. Vide ou toute autre valeur : le job ne tourne pas.

### Limites

- Republier sous la même version ne rafraîchit pas Nexus : relever `<Version>`.
- La description de la page, son résumé et ses images ne sont pas gérés : seuls le fichier et son changelog suivent.
- Une version éditée à la main sur Nexus doit garder la forme exacte de `Directory.Build.props` (`1.0.0`, pas `1`),
  sinon le job la renvoie.

## Fichier prêt à l'emploi

Le mod déjà construit pour Bloodborne 1.09 (CUSA03173), avec les réglages par défaut (6 balles, icône par défaut) : un
fichier `ready` de `release/nexus.json`, envoyé depuis le poste du mainteneur. Il contient des fichiers du jeu
modifiés : la CI n'a pas de fichiers du jeu, et l'archive ne va ni dans git ni dans la release GitHub.

### Construire

Une fois la release GitHub `v<version>` publiée par la CI :

```powershell
.\release\ready.ps1 -Version <version> -Game <dossier du jeu dumpé>
```

Le script télécharge l'outil de la release, vérifie son attestation et le construit depuis le jeu seul (commande
`build`, sans couches bbport) avec les réglages par défaut. Il produit
`artifacts/bb-repair-tool-<version>-ready-1.09.zip` et son `.sha256` :

| Contenu | Rôle |
|---|---|
| `RepairTool/dvdroot_ps4/...` | Le mod, chargé tel quel par bbport (`mods\`) ; sous shadPS4, son contenu se copie dans `<jeu>-mods\dvdroot_ps4` |
| `RepairTool/repair-tool.json` | Le manifeste de l'outil : `install bbport` et `uninstall bbport` reconnaissent ce mod et peuvent le remplacer ou le retirer (inutilisé sous shadPS4) |
| `RepairTool/README.txt` | Installation, désinstallation, compatibilité (anglais et français) : `release/ready/README.txt` |

Cette archive n'a pas d'attestation propre : seul l'outil qui la construit en a une.

### Publier

- **Premier envoi** : à la main (formulaire de la section [Fichiers](#fichiers)), puis le `fileId` reporté dans le
  fichier `ready` de `release/nexus.json`. Un fichier déclaré y entre avec `"fileId": null` : `check` le vérifie,
  `publish` refuse de partir tant que son premier envoi n'a pas été fait ainsi.
- **Versions suivantes** : la clé d'API Nexus dans `NEXUS_API_KEY`, le temps de la commande, puis

  ```sh
  python -m release.nexus publish --file ready --version <version> --archive artifacts/bb-repair-tool-<version>-ready-1.09.zip
  ```

  Même publieur que la CI : une version déjà présente ne repart pas, la précédente passe aux archives, le changelog
  de la version n'est ajouté qu'une fois pour les deux fichiers.
