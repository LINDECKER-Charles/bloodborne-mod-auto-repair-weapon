Bloodborne - Repair Tool
https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon

=== ENGLISH ===

Repair Powder: a hunter tool sold by the Bath Messengers in the Hunter's Dream (3000 echoes), always available. One use
repairs the right-hand weapon in your hand (or both right-hand weapons, see SETTINGS), with a 2-second halo on the
weapon, for 4 to 6 Quicksilver Bullets (6 by default). Any weapon, elemental gems included.

This archive holds a tool and an icon image, not game files. It builds the mod on your machine from YOUR OWN copy of
Bloodborne (PS4 CUSA03173, patch 1.09), on top of what the game loads, for bbport or shadPS4 (Windows). Confirmed in
game on bbport; shadPS4 uses the same game files but has not been tested in game yet: please report what you see. Pick
one target per game: bbport also loads shadPS4's "<game>-mods" folder, so installing for both would add the tool
twice.

BEFORE INSTALLING
  bbport : launch the game once under bbport: the tool reads what bbport loaded at its last start.

INSTALL
  bbport  : double-click install-bbport.cmd, then restart the game. If you use other mods, put RepairTool last in
            bbport's "Mods & patches". The tool finds bbport next to the game its launcher plays. Not found, or more
            than one? Drop your bbport folder (the one holding Bloodborne.exe) onto the .cmd file instead.
  shadPS4 : double-click install-shadps4.cmd, then restart the game. The tool finds Bloodborne among shadPS4's game
            folders. Not found, or more than one? Drop the game folder shadPS4 runs (the one holding eboot.bin) onto
            the .cmd file instead. It installs into "<game>-mods", the folder next to the game folder, which shadPS4
            reads before the update and the game. That folder is shared by every mod: the tool builds on the files
            other mods already put there, keeps a copy of them and puts them back on uninstall.
  The tool shows the folder it uses. To keep it, copy local.settings.example.json to local.settings.json and fill it in
  (bbportDir, shadps4GameDir, gameDir).
  Run the install again after adding or changing another mod.
  plan-bbport.cmd and plan-shadps4.cmd show what would be built, without installing anything.

UNINSTALL
  1. Sell or throw away every Repair Powder, carried and in storage: without the mod, the game no longer knows the item.
  2. bbport  : double-click uninstall-bbport.cmd. It deletes mods\RepairTool, and only if that folder holds this tool's
               manifest.
     shadPS4 : double-click uninstall-shadps4.cmd. It removes only the tool's files from "<game>-mods", puts back the
               files of other mods it was built on, and removes the folders left empty. If a file it wrote was replaced
               since (by another mod), it stops and changes nothing.
  3. Restart the game.
  If shadPS4 and bbport share one game folder, a mod installed for shadPS4 is also active in bbport: only
  uninstall-shadps4.cmd removes it.

SETTINGS
  Edit config\repair-tool.json, then run the install again.
    bulletCost  Quicksilver Bullets per use: 4, 5 or 6 (default 6).
    repair      Weapons one use repairs: "held", the right-hand weapon in your hand (default), or "both", both
                right-hand weapons.
    icon        PNG image for the item, path relative to that file. Shipped: config\repair-powder.png, Dark Souls III's
                Repair Powder. Replace that file or point icon to your own PNG; null gives the Empty Phantasm Shell's
                icon. If the file icon names is missing, the tool warns and keeps the shell's icon.

NOTES
  - The console messages are in French. "Erreur" lines explain what is missing (usually a folder).
  - Windows may warn that the publisher is unknown: the executable is not code-signed. It is built from the public
    source by GitHub Actions, and never connects to the internet.
  - Only local game files change and the executable is not patched; online play is kept under bbport. Nothing is
    claimed for shadPS4.
  - The files the tool generates (*.dcx) contain FromSoftware data: do not share them.
  - Repair Powder icon from Dark Souls III © FromSoftware / Bandai Namco Entertainment, via the Dark Souls Wiki
    (Fandom); not covered by the MIT license.

Full documentation, troubleshooting and source code: see the GitHub page above.

=== FRANÇAIS ===

Poudre de réparation : un outil de chasseur vendu par les Messagers du bain, dans le Rêve du chasseur (3000 échos),
toujours disponible. Un usage répare l'arme de main droite tenue en main (ou les deux armes de main droite, voir
RÉGLAGES), avec un halo de 2 secondes sur l'arme, contre 4 à 6 Balles de vif-argent (6 par défaut). Toute arme,
gemmes élémentaires comprises.

Cette archive contient un outil et une image d'icône, pas de fichier du jeu. Il génère le mod sur ta machine depuis TA
PROPRE copie de Bloodborne (PS4 CUSA03173, version 1.09), par-dessus ce que le jeu charge, pour bbport ou shadPS4
(Windows). Confirmé en jeu sous bbport ; shadPS4 utilise les mêmes fichiers du jeu mais n'a pas encore été testé en
jeu : dis-nous ce que tu constates. Choisis une seule cible par jeu : bbport charge aussi le dossier « <jeu>-mods » de
shadPS4, donc installer pour les deux ajouterait l'outil deux fois.

AVANT D'INSTALLER
  bbport : lance le jeu une fois sous bbport : l'outil lit ce que bbport a chargé à son dernier lancement.

INSTALLER
  bbport  : double-clique install-bbport.cmd, puis relance le jeu. Si tu utilises d'autres mods, place RepairTool en
            dernier dans « Mods & patches » de bbport. L'outil trouve bbport à côté du jeu que lance son launcher.
            Introuvable, ou plusieurs candidats ? Glisse plutôt ton dossier bbport (celui qui contient
            Bloodborne.exe) sur le .cmd.
  shadPS4 : double-clique install-shadps4.cmd, puis relance le jeu. L'outil trouve Bloodborne parmi les dossiers de
            jeux de shadPS4. Introuvable, ou plusieurs candidats ? Glisse plutôt le dossier du jeu que lance
            shadPS4 (celui qui contient eboot.bin) sur le .cmd. Il installe dans « <jeu>-mods », le dossier voisin du
            dossier du jeu, que shadPS4 lit avant la mise à jour et le jeu. Ce dossier est commun à tous les mods :
            l'outil construit sur les fichiers que d'autres mods y ont déjà mis, en garde une copie et la remet en
            place à la désinstallation.
  L'outil affiche le dossier retenu. Pour le retenir, copie local.settings.example.json en local.settings.json et
  renseigne-le (bbportDir, shadps4GameDir, gameDir).
  Relance l'installation après avoir ajouté ou modifié un autre mod.
  plan-bbport.cmd et plan-shadps4.cmd montrent ce qui serait construit, sans rien installer.

DÉSINSTALLER
  1. Vends ou jette toutes les Poudres de réparation, portées et au stockage : sans le mod, le jeu ne connaît plus
     l'objet.
  2. bbport  : double-clique uninstall-bbport.cmd. Il supprime mods\RepairTool, et seulement si ce dossier porte le
               manifeste de cet outil.
     shadPS4 : double-clique uninstall-shadps4.cmd. Il retire seulement les fichiers de l'outil de « <jeu>-mods », remet
               en place ceux des autres mods sur lesquels il était construit, et supprime les dossiers laissés
               vides. Si un fichier qu'il a écrit a été remplacé depuis (par un autre mod), il s'arrête sans rien
               changer.
  3. Relance le jeu.
  Si shadPS4 et bbport partagent un même dossier de jeu, un mod installé pour shadPS4 est aussi actif sous bbport :
  seul uninstall-shadps4.cmd le retire.

RÉGLAGES
  Modifie config\repair-tool.json, puis relance l'installation.
    bulletCost  Balles de vif-argent par usage : 4, 5 ou 6 (6 par défaut).
    repair      Armes réparées par usage : "held", l'arme de main droite tenue en main (par défaut), ou "both", les
                deux armes de main droite.
    icon        Image PNG de l'objet, chemin relatif à ce fichier. Livrée : config\repair-powder.png, la Poudre de
                réparation de Dark Souls III. Remplace ce fichier ou pointe icon vers ton PNG ; null donne l'icône de
                la Carapace de fantasme vide. Si le fichier que nomme icon est absent, l'outil prévient et garde
                l'icône de la Carapace.

À SAVOIR
  - Les messages de la console sont en français. Les lignes « Erreur » disent ce qui manque (souvent un dossier).
  - Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis le code public par
    GitHub Actions et ne se connecte jamais à internet.
  - Seuls des fichiers de jeu locaux changent, et l'exécutable n'est pas patché ; le jeu en ligne reste possible sous
    bbport. Rien n'est affirmé pour shadPS4.
  - Les fichiers générés (*.dcx) contiennent des données de FromSoftware : ne les partage pas.
  - Icône de la Poudre de réparation tirée de Dark Souls III © FromSoftware / Bandai Namco Entertainment, via le Dark
    Souls Wiki (Fandom) ; elle ne relève pas de la licence MIT.

Documentation complète, dépannage et code source : page GitHub ci-dessus.
