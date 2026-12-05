<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Repair Tool</h1>

<p align="center">
  <i>Un mod Bloodborne pour <b>bbport</b> et <b>shadPS4</b> — par <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><a href="README.md">English</a> · <b>Français</b></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon?color=c9a25e&labelColor=131718" alt="Release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/tourne%20sur-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Tourne sur bbport et shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-MIT-dbd9d5?labelColor=131718" alt="Licence : MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Repair Tool — un outil de chasseur qui répare les armes contre des Balles de vif-argent" width="100%"></p>

<p align="center">
  Un outil de chasseur, la <b>Poudre de réparation</b>, vendue par les Messagers du bain : un usage répare l'arme de main droite<br>
  tenue en main contre quelques Balles de vif-argent.<br>
  <b>Plus besoin de retourner à l'atelier avec une arme usée.</b>
</p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest"><img src="https://img.shields.io/badge/T%C3%A9l%C3%A9charger%20(GitHub)-pr%C3%AAt%20%C3%A0%20l'emploi%20%C2%B7%20outil-9c7c4a?style=for-the-badge&labelColor=131718" alt="Télécharger depuis GitHub : le mod prêt à l'emploi, ou l'outil"></a>
  &nbsp;
  <a href="docs/TECHNICAL.fr.md"><img src="https://img.shields.io/badge/Fiche%20technique-%E2%86%92-c9a25e?style=for-the-badge&labelColor=131718" alt="Fiche technique"></a>
</p>

## Comment ça marche

<p align="center"><img src="docs/images/item.png" alt="La fiche de la Poudre de réparation : icône, nom et textes, et sa ligne dans la boutique des Messagers du bain" width="100%"></p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Acheter la Poudre de réparation aux Messagers du bain, l'utiliser, l'arme tenue en main est réparée" width="100%"></p>

La **Poudre de réparation** (**Repair Powder** dans le jeu en anglais) est en vente chez les Messagers du bain, dans le
Rêve du chasseur, pour 3000 échos, dans leurs cinq assortiments : elle est toujours disponible. Équipée comme outil de
chasseur, elle s'utilise comme un papier : un halo de 2 secondes apparaît sur l'arme, et **l'arme de main droite
tenue en main est réparée**. Confirmé en jeu sous bbport : achat, réparation et icône. **shadPS4 utilise les mêmes fichiers du jeu mais n'a pas encore été testé en jeu.** Ça ne marche pas chez toi ?
[Ouvre une issue](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/issues/new?template=bug_report.yml).

- **Coût** : chaque usage consomme **4 à 6 Balles de vif-argent**, 6 par défaut. Se règle dans
  [`config/repair-tool.json`](config/repair-tool.json) (`bulletCost`).
- **Arme réparée** : l'arme de main droite tenue en main, par défaut. Pour réparer plutôt **les deux armes de main
  droite**, comme en 1.0.1, mettre `repair` à `"both"` dans le même fichier, ou prendre l'autre fichier prêt à
  l'emploi (voir Installation).
- **Toute arme**, gemmes élémentaires comprises : les limites d'usage des papiers sont retirées. Les armes à feu ne
  s'usent pas.
- **Remplace l'effet d'un papier actif** sur l'arme, comme le ferait un autre papier.
- **Icône** : la Poudre de réparation de Dark Souls III, livrée avec l'outil (`config/repair-powder.png`). Mets ta
  propre image PNG (`icon` dans le même fichier), ou `null` pour celle de la Carapace de fantasme vide.

## Installation

<p align="center"><img src="docs/images/install.png" alt="Trois façons d'installer : prêt à l'emploi depuis GitHub ou Nexus Mods, avec l'outil depuis GitHub, ou avec l'application Windows Bloodborne Legendary Run" width="100%"></p>

Demande **bbport** ou **shadPS4** et Bloodborne PS4 (CUSA03173, version 1.09). Choisis **une seule cible par jeu** :
bbport charge aussi le dossier `<jeu>-mods` de shadPS4, donc installer pour les deux ajouterait le mod deux fois. Trois
façons :

### 1. Prêt à l'emploi, depuis GitHub ou Nexus Mods

Le mod déjà construit pour la version 1.09, avec les réglages par défaut (6 balles, icône de la Poudre de réparation),
qui répare l'arme tenue en main : `bb-repair-tool-<version>-ready-1.09.zip` dans la
[dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest), ou le même
fichier sur [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/858). C'est une simple archive, sans exécutable.

**Variante : les deux armes de main droite.** `bb-repair-tool-<version>-ready-both-1.09.zip` est le même mod, mais un
usage répare les deux armes de main droite, comme en 1.0.1. Il est dans la même release, et sur Nexus Mods comme
fichier facultatif. N'installer **qu'un seul des deux fichiers** : ils s'extraient dans le même dossier (`mods\RepairTool`
sous bbport) ou sur les mêmes fichiers de `<jeu>-mods` (shadPS4), donc le second remplace le premier. Les étapes
ci-dessous sont les mêmes.

- **bbport** : l'extraire dans le dossier `mods` de bbport pour obtenir `mods\RepairTool\dvdroot_ps4`, puis relancer
  le jeu : bbport active de lui-même le nouveau dossier.
- **shadPS4** : copier `RepairTool\dvdroot_ps4` dans `<jeu>-mods` pour obtenir `<jeu>-mods\dvdroot_ps4`, le dossier
  voisin du dossier du jeu (pour `D:\Jeux\CUSA03173` : `D:\Jeux\CUSA03173-mods`), **et** copier
  `RepairTool\repair-tool.json` dans `<jeu>-mods\.repair-tool\` (créer ce dossier). Puis relancer le jeu. Avec ce
  manifeste, l'outil reconnaît l'installation : il peut la remplacer ou la retirer.

Il remplace des fichiers du jeu en entier (dont `menu/common.tpf.dcx`, l'atlas du menu), donc ne se cumule pas avec un
autre mod qui remplace les mêmes, mods d'icônes de menu compris, et sous shadPS4 la copie écrase les mêmes fichiers de
l'autre mod dans `-mods` (ils sont perdus, pas conservés) : avec d'autres mods, ou pour régler ton coût en balles ou
ton icône, prendre l'outil.

### 2. Avec l'outil, depuis GitHub

L'outil construit le mod depuis **ton propre dump**, par-dessus tes autres mods, avec ton coût en balles et ton icône.
Il n'est distribué que sur GitHub. Sous bbport, **lance d'abord le jeu une fois** : l'outil construit sur ce que bbport
a chargé à son dernier lancement.

1. **Extraire** `bb-repair-tool-<version>-win-x64.zip` depuis la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) où tu
   veux — **pas** dans le dossier `mods` de bbport.
2. *(Facultatif)* Modifier `config\repair-tool.json` : le coût en balles, les armes réparées (`repair` : `"held"` ou
   `"both"`), et ta propre icône.
3. **Double-cliquer** le script de ta cible ; il affiche le dossier retenu avant d'installer. Introuvable, ou
   plusieurs candidats ? Glisser plutôt le dossier sur le script.
   - **bbport** : `install-bbport.cmd`. Il trouve bbport à côté du jeu que lance son launcher. Glisser ton dossier
     bbport (celui qui contient `Bloodborne.exe`).
   - **shadPS4** : `install-shadps4.cmd`. Il trouve Bloodborne parmi les dossiers de jeux de shadPS4. Glisser le
     dossier du jeu que lance shadPS4 (celui qui contient `eboot.bin`).
4. **Relancer le jeu.** bbport active de lui-même le nouveau dossier `RepairTool` ; place **RepairTool en dernier**
   dans sa page « Mods & patches » si tu utilises d'autres mods. shadPS4 lit le mod tel quel dans `<jeu>-mods`.

`plan-bbport.cmd` et `plan-shadps4.cmd` montrent ce que l'outil construirait, sans rien installer. Après avoir ajouté
ou modifié un autre mod, relancer l'installation.

> Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis ce dépôt par GitHub
> Actions et ne se connecte jamais à internet. Autres systèmes :
> [compiler depuis les sources](docs/TECHNICAL.fr.md#développement). Pour vérifier le téléchargement :
> [vérifier une release](SECURITY.md#verify-a-release) (en anglais).

### 3. Avec Bloodborne Legendary Run, application Windows

L'application Windows [Bloodborne Legendary Run](https://bloodborne-legendary-run.com/fr/download) lance l'outil pour
toi : sa page **Modding** télécharge `bb-repair-tool-<version>-win-x64.zip` depuis la dernière release et construit le
mod depuis ton propre jeu, avec les réglages par défaut (6 balles, l'arme tenue en main, l'icône de la Poudre de
réparation).

1. **Se connecter** et ouvrir **Modding**. L'application trouve seule bbport (affiché « Bloodborne PC Port ») et
   Bloodborne dans shadPS4.
2. **Fermer** le jeu et le lanceur de bbport, puis cliquer sur **Installer** à côté de ta cible. La construction
   prend 1 à 2 min.
3. **Lancer le jeu.** La même page signale les nouvelles versions (**Mettre à jour**), active, désactive et
   désinstalle le mod.

Sous bbport, lance d'abord le jeu une fois, comme pour l'outil ; le mod se construit sur tes autres mods, donc
réinstalle-le depuis la page après les avoir changés. Pour ton coût en balles, les deux armes ou ta propre icône,
prendre l'outil. Une seule façon à la fois : si tu as installé le mod à la main, désinstalle-le d'abord. Avec
[Auto-refill from Storage](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage) aussi, installe
d'abord Auto-refill ; sous bbport, lance le jeu une fois avant d'installer Repair Tool, pour qu'il se construise
par-dessus.

## Désinstallation

1. **Vendre ou jeter toutes les Poudres de réparation** portées et stockées : sans le mod, le jeu ne connaît plus
   l'objet.
2. Retirer le mod :
   - **prêt à l'emploi** : supprimer `mods\RepairTool` (bbport), ou les fichiers copiés et `<jeu>-mods\.repair-tool`
     (shadPS4) ; ou utiliser les scripts de l'outil ci-dessous, qui le reconnaissent ;
   - **avec l'outil** : **double-cliquer** le script de ta cible, dans le dossier extrait (ou y glisser le même
     dossier qu'à l'installation) :
     - **bbport** — `uninstall-bbport.cmd` : il supprime `mods\RepairTool`, et seulement si ce dossier porte le
       manifeste de l'outil ;
     - **shadPS4** — `uninstall-shadps4.cmd` : il retire les fichiers de l'outil de `<jeu>-mods`, remet en place
       ceux des autres mods sur lesquels il était construit, et supprime les dossiers qu'il laisse vides.
   - **avec Bloodborne Legendary Run** : cliquer sur **Désinstaller** dans sa page **Modding**.
3. **Relancer le jeu.**

L'outil ne retire que ce qu'il a posé, et s'arrête sans rien changer si un fichier n'est pas le sien (remplacé depuis
par un autre mod, par exemple). Tes sauvegardes ne sont pas touchées. Si shadPS4 et bbport partagent un même dossier
de jeu, un mod installé pour shadPS4 est aussi actif sous bbport : seul `uninstall-shadps4.cmd` le retire.

## Bon à savoir

<table>
  <tr>
    <td width="50%" valign="top"><b>Fichiers du jeu</b><br>Aucun dans ce dépôt ni dans l'outil (hors une image d'icône de Dark Souls III) : l'outil génère
    le mod depuis tes propres fichiers du jeu. Le fichier prêt à l'emploi (releases GitHub, Nexus Mods) porte les
    fichiers modifiés, construits de la même façon depuis la version 1.09, et aucun exécutable.</td>
    <td width="50%" valign="top"><b>En ligne</b><br>Seuls des fichiers de jeu locaux changent, rien n'est envoyé au
    serveur. Pas de patch de l'exécutable ; sous bbport, le jeu en ligne reste possible.</td>
  </tr>
  <tr>
    <td valign="top"><b>Autres mods</b><br>L'outil construit par-dessus ce que le jeu charge (couches de bbport, ou
    mise à jour et dossier <code>-mods</code> de shadPS4) : il
    <a href="docs/TECHNICAL.fr.md#compatibilité">se cumule</a> avec les mods qui modifient les mêmes fichiers. Sous
    bbport, RepairTool doit être chargé en dernier.</td>
    <td valign="top"><b>Où l'acheter</b><br>Messagers du bain, dans le Rêve du chasseur : 3000 échos, toujours
    disponible.</td>
  </tr>
</table>

## Fiche technique

Fonctionnement interne, ligne de commande, configuration, compatibilité, test en jeu et développement :
**[docs/TECHNICAL.fr.md](docs/TECHNICAL.fr.md)**.

[Principe](docs/TECHNICAL.fr.md#principe) ·
[Ligne de commande](docs/TECHNICAL.fr.md#ligne-de-commande) ·
[Configuration](docs/TECHNICAL.fr.md#configuration) ·
[Compatibilité](docs/TECHNICAL.fr.md#compatibilité) ·
[Tester en jeu](docs/TECHNICAL.fr.md#tester-en-jeu) ·
[Développement](docs/TECHNICAL.fr.md#développement)

---

<sub>Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Code sous [licence MIT](LICENSE). Les illustrations
montrent des images du jeu © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, et le logo
Bloodborne Legendary Run appartient à son projet : ni les unes ni l'autre ne relèvent de la licence MIT
([crédits](docs/images/CREDITS.md)). Icône de la Poudre de réparation tirée de Dark Souls III © FromSoftware / Bandai Namco Entertainment, via le Dark Souls Wiki (Fandom) ; elle ne relève pas de la licence MIT.</sub>
