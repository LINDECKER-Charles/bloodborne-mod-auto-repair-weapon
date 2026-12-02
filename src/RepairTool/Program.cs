using System.CommandLine;
using Bloodborne.Formats;
using RepairTool;
using RepairTool.Deployment;
using RepairTool.Imaging;
using RepairTool.Layering;
using RepairTool.Patching;

var targetArgument = new Argument<InstallTarget>("cible") { Description = "bbport ou shadps4." };
var bbportOption = new Option<string?>("--bbport")
{
    Description = "bbport : son dossier (contient Bloodborne.exe). Défaut : bbportDir de local.settings.json, sinon cherché près du jeu de son launcher, puis au-dessus de l'outil.",
};
var gameOption = new Option<string?>("--game")
{
    Description = "bbport : le jeu dumpé à lire (défaut : gameDir de local.settings.json, sinon celui du launcher, sinon <bbport>\\rom). " +
                  "shadPS4 : le jeu qu'il lance, contient eboot.bin (défaut : shadps4GameDir, sinon cherché dans ses dossiers de jeux).",
};
var configOption = new Option<string>("--config")
{
    Description = $"Réglages de l'outil (défaut : config\\repair-tool.json à côté de l'exécutable ; absent = {ToolConfig.MaxBullets} balles).",
    DefaultValueFactory = _ => ToolConfig.DefaultPath,
};

var install = new Command("install", "Construit le mod sur ce que le jeu charge (autres mods compris), puis l'installe pour bbport ou shadPS4.")
{
    targetArgument, bbportOption, gameOption, configOption,
};
install.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    var icon = LoadIcon(config);
    var installed = Target(result) is { } bbport
        ? BbportInstaller.Install(bbport, config, icon)
        : InstallShadps4(Shadps4Game(result), config, icon);
    Console.WriteLine($"Installé : {installed.Folder} ({installed.FileCount} fichiers, {config.BulletCost} balles par usage)");
    foreach (var warning in installed.Warnings)
    {
        Console.WriteLine($"Attention : {warning}");
    }

    Console.WriteLine("Relance le jeu pour charger le mod.");
}));

var uninstall = new Command("uninstall", "Retire le mod (seulement ce que cet outil a posé).") { targetArgument, bbportOption, gameOption };
uninstall.SetAction(result => Run(() =>
{
    var removed = Target(result) is { } bbport
        ? BbportInstaller.Uninstall(bbport)
        : Shadps4Installer.Uninstall(Shadps4Game(result).ModsRoot);
    Console.WriteLine($"Retiré de : {removed}");
}));

var plan = new Command("plan", "Montre les réglages, les dossiers trouvés et la base de chaque fichier que le mod construirait, sans rien écrire.")
{
    targetArgument, bbportOption, gameOption, configOption,
};
plan.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    Console.WriteLine($"Coût : {config.BulletCost} balles de vif-argent par usage");
    var icon = LoadIcon(config);
    Console.WriteLine(icon is null ? "Icône : celle de la Carapace" : $"Icône : {config.IconPath} ({icon.Width}×{icon.Height})");
    LayeredFiles files;
    if (Target(result) is { } bbport)
    {
        BbportInstaller.EnsureNotInOverlay(bbport);
        files = bbport.BaseFiles(BbportInstaller.FolderName);
        foreach (var name in bbport.MissingLayers(BbportInstaller.FolderName))
        {
            Console.WriteLine($"Ignorée (dossier absent) : {name}");
        }
    }
    else
    {
        var game = Shadps4Game(result);
        files = Shadps4Installer.BaseFiles(game, game.ModsRoot);
        Console.WriteLine(Shadps4Installer.IsInstalled(game.ModsRoot) ? "État : installé, sera remplacé" : "État : pas installé");
    }

    Console.WriteLine($"Couches : {string.Join(" < ", files.Layers.Select(l => l.Name).Distinct())}");
    foreach (var group in ModPatcher.Targets(files, icon is not null).GroupBy(path => files.Source(path)?.Name ?? "(absent)"))
    {
        Console.WriteLine($"{group.Key} : {group.Count()} fichiers ({string.Join(", ", group.Take(3))}{(group.Count() > 3 ? ", ..." : "")})");
    }
}));

var buildGameOption = new Option<string>("--game") { Description = "Dossier du jeu dumpé (contient dvdroot_ps4).", Required = true };
var outOption = new Option<string>("--out")
{
    Description = "Dossier où écrire le mod : <out>\\RepairTool est créé, ou remplacé s'il vient de cet outil.",
    Required = true,
};
var build = new Command("build", "Construit le mod depuis le jeu seul, sans autre mod, dans <out>\\RepairTool.") { buildGameOption, outOption, configOption };
build.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    var built = BbportInstaller.Build(GameInstall.Open(result.GetValue(buildGameOption)!), result.GetValue(outOption)!, config, LoadIcon(config));
    Console.WriteLine($"Construit : {built.Folder} ({built.FileCount} fichiers, {config.BulletCost} balles par usage)");
}));

var root = new RootCommand("Bloodborne — outil de chasseur qui répare les armes contre des balles de vif-argent (bbport et shadPS4).")
{
    plan, install, uninstall, build,
};
return root.Parse(args).Invoke();

// The command line wins over local.settings.json, which wins over detection.
// bbport: the install it names; shadPS4: null, its game comes from Shadps4Game.
Bbport? Target(ParseResult result)
{
    if (result.GetValue(targetArgument) == InstallTarget.Shadps4)
    {
        return result.GetValue(bbportOption) is null ? null : throw new ModException("--bbport ne sert qu'à bbport.");
    }

    var settings = LocalSettings.Load(LocalSettings.DefaultPath);
    var bbport = Bbport.Locate(result.GetValue(bbportOption) ?? settings.BbportDir, result.GetValue(gameOption) ?? settings.GameDir, AppContext.BaseDirectory);
    Console.WriteLine($"bbport : {bbport.Root}");
    Console.WriteLine($"Jeu : {bbport.Game.Root}");
    return bbport;
}

GameInstall Shadps4Game(ParseResult result)
{
    var settings = LocalSettings.Load(LocalSettings.DefaultPath);
    var game = GameInstall.Open(result.GetValue(gameOption) ?? settings.Shadps4GameDir
                                ?? Shadps4Locator.FindOne(Shadps4Settings.Load(Shadps4Settings.DefaultPath)));
    Console.WriteLine($"Jeu (shadPS4) : {game.Root}");
    Console.WriteLine($"Dossier des mods : {game.ModsRoot}");
    return game;
}

static InstallResult InstallShadps4(GameInstall game, ToolConfig config, RgbaImage? icon)
{
    var installed = Shadps4Installer.Install(game, game.ModsRoot, config, icon);
    return Bbport.LauncherGameDir() is { } played
           && string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(played)), game.Root, StringComparison.OrdinalIgnoreCase)
        ? installed with
        {
            Warnings = [.. installed.Warnings, $"bbport joue aussi ce jeu et charge {game.ModsRoot} : le mod y est actif aussi, et seul « uninstall shadps4 » le retire."],
        }
        : installed;
}

static RgbaImage? LoadIcon(ToolConfig config)
{
    if (config.IconPath is not { } path)
    {
        return null;
    }

    if (!File.Exists(path))
    {
        Console.WriteLine($"Icône introuvable ({path}) : l'outil garde celle de la Carapace.");
        return null;
    }

    try
    {
        return Png.Read(File.ReadAllBytes(path));
    }
    catch (InvalidDataException e)
    {
        throw new ModException($"{path} : {e.Message}", e);
    }
}

static int Run(Action action)
{
    try
    {
        action();
        return 0;
    }
    catch (Exception e) when (e is ModException or InvalidOperationException or IOException or UnauthorizedAccessException
                                  or GameFileFormatException)
    {
        Console.Error.WriteLine($"Erreur : {e.Message}");
        return 1;
    }
}
