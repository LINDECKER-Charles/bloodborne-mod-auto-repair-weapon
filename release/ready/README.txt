Bloodborne - Repair Tool (ready to use, game 1.09)
https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon

=== ENGLISH ===

Repair Powder: a hunter tool sold by the Bath Messengers in the Hunter's Dream (3000 echoes), always available. One use
repairs {REPAIRS_EN}, with a 2-second halo on the weapon, for 6 Quicksilver Bullets. Any weapon,
elemental gems included.

This is the mod already built, for Bloodborne PS4 CUSA03173 at patch 1.09, with the default settings (6 bullets,
Repair Powder icon, from Dark Souls III). It replaces these game files: param\gameparam\gameparam.parambnd.dcx,
event\common.emevd.dcx, msg\<language>\item.msgbnd.dcx for every language, and the icon files
menu\menu_knowledge_00184.tpf.dcx and menu\common.tpf.dcx (26 files in all).

Confirmed in game on bbport. shadPS4 uses the same game files but has not been tested in game yet: please report what
you see.

TWO VERSIONS
  Main version, one use repairs the weapon in your hand:   {MAIN_ARCHIVE}
  Alternative, one use repairs both right-hand weapons:    {BOTH_ARCHIVE}
  This archive: {THIS_ARCHIVE}
  Install only one: both go to the same folder, and the second replaces the first.

INSTALL
  bbport  : extract this archive into bbport's mods folder, so that you get mods\RepairTool\dvdroot_ps4.
            Restart the game: bbport enables a new mod folder by itself ("Mods & patches").
  shadPS4 : copy RepairTool\dvdroot_ps4 into the "-mods" folder next to the game folder, so that you get
            <game>-mods\dvdroot_ps4 (for a game in D:\Games\CUSA03173: D:\Games\CUSA03173-mods\dvdroot_ps4),
            AND copy RepairTool\repair-tool.json into <game>-mods\.repair-tool\ (create that folder). With that
            manifest, the tool (bb-repair-tool) recognises the install: it can replace or remove it.
            Restart the game.
  Pick one target per game: bbport also loads shadPS4's "-mods" folder.

UNINSTALL
  1. Sell or throw away every Repair Powder, carried and in storage: without the mod, the game no longer knows the item.
  2. bbport  : delete mods\RepairTool.
     shadPS4 : delete the files you copied from "<game>-mods\dvdroot_ps4" and the folder <game>-mods\.repair-tool,
               or run the tool's uninstall-shadps4.cmd.
  3. Restart the game.

COMPATIBILITY
  It replaces whole files: with another mod that replaces the same ones (for example the ready-to-use file of
  Auto-refill from Storage, which replaces gameparam, or a menu/UI icon mod, which replaces menu\common.tpf.dcx), the
  last one loaded wins and the other's changes are lost. Under
  shadPS4, the copy overwrites the other mod's same files in "-mods".
  To choose your own bullet cost, icon or repaired weapons, play another version of the game, or keep other mods, use
  the tool instead
  (bb-repair-tool, Windows, from GitHub: https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest):
  it builds the mod on top of what the game loads (bbport or shadPS4), keeping the other mods' files, and can replace
  or remove this one under bbport and shadPS4.

This file contains FromSoftware data: please do not re-upload it. Link the mod page instead.
Repair Powder icon from Dark Souls III © FromSoftware / Bandai Namco Entertainment, via the Dark Souls Wiki (Fandom);
not covered by the MIT license.

=== FRANÇAIS ===

Poudre de réparation : un outil de chasseur vendu par les Messagers du bain, dans le Rêve du chasseur (3000 échos),
toujours disponible. Un usage répare {REPAIRS_FR}, avec un halo de 2 secondes sur l'arme, contre 6
Balles de vif-argent. Toute arme, gemmes élémentaires comprises.

C'est le mod déjà construit, pour Bloodborne PS4 CUSA03173 en version 1.09, avec les réglages par défaut (6 balles,
icône de la Poudre de réparation, de Dark Souls III). Il remplace ces fichiers du jeu :
param\gameparam\gameparam.parambnd.dcx, event\common.emevd.dcx, msg\<langue>\item.msgbnd.dcx pour chaque langue, et les
fichiers d'icône menu\menu_knowledge_00184.tpf.dcx et menu\common.tpf.dcx (26 fichiers au total).

Confirmé en jeu sous bbport. shadPS4 utilise les mêmes fichiers du jeu mais n'a pas encore été testé en jeu : dis-nous
ce que tu constates.

DEUX VERSIONS
  Version principale, un usage répare l'arme tenue en main :   {MAIN_ARCHIVE}
  Variante, un usage répare les deux armes de main droite :    {BOTH_ARCHIVE}
  Cette archive : {THIS_ARCHIVE}
  N'en installe qu'une : les deux vont dans le même dossier, et la seconde remplace la première.

INSTALLER
  bbport  : extrais cette archive dans le dossier mods de bbport, pour obtenir mods\RepairTool\dvdroot_ps4.
            Relance le jeu : bbport active seul un nouveau dossier de mod (« Mods & patches »).
  shadPS4 : copie RepairTool\dvdroot_ps4 dans le dossier « -mods » voisin du dossier du jeu, pour obtenir
            <jeu>-mods\dvdroot_ps4 (pour un jeu dans D:\Jeux\CUSA03173 : D:\Jeux\CUSA03173-mods\dvdroot_ps4),
            ET copie RepairTool\repair-tool.json dans <jeu>-mods\.repair-tool\ (crée ce dossier). Avec ce
            manifeste, l'outil (bb-repair-tool) reconnaît l'installation : il peut la remplacer ou la retirer.
            Relance le jeu.
  Choisis une seule cible par jeu : bbport charge aussi le dossier « -mods » de shadPS4.

DÉSINSTALLER
  1. Vends ou jette toutes les Poudres de réparation, portées et au stockage : sans le mod, le jeu ne connaît plus
     l'objet.
  2. bbport  : supprime mods\RepairTool.
     shadPS4 : supprime de « <jeu>-mods\dvdroot_ps4 » les fichiers que tu as copiés et le dossier
               <jeu>-mods\.repair-tool, ou lance uninstall-shadps4.cmd de l'outil.
  3. Relance le jeu.

COMPATIBILITÉ
  Il remplace des fichiers entiers : avec un autre mod qui remplace les mêmes (par exemple le fichier prêt à l'emploi
  d'Auto-refill from Storage, qui remplace gameparam, ou un mod d'icônes de menu, qui remplace menu\common.tpf.dcx), le
  dernier chargé gagne et les changements de l'autre sont
  perdus. Sous shadPS4, la copie écrase les mêmes fichiers de l'autre mod dans « -mods ».
  Pour choisir ton coût en balles, ton icône ou les armes réparées, jouer une autre version du jeu ou garder d'autres
  mods, prends
  plutôt l'outil (bb-repair-tool, Windows, sur GitHub : https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) :
  il construit le mod par-dessus ce que le jeu charge (bbport ou shadPS4), en gardant les fichiers des autres mods, et
  peut remplacer ou retirer celui-ci sous bbport et shadPS4.

Ce fichier contient des données de FromSoftware : merci de ne pas le réuploader. Partage plutôt la page du mod.
Icône de la Poudre de réparation tirée de Dark Souls III © FromSoftware / Bandai Namco Entertainment, via le Dark Souls
Wiki (Fandom) ; elle ne relève pas de la licence MIT.
