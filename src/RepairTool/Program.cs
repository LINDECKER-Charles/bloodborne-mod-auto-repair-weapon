using System.CommandLine;
using Bloodborne.Formats;
using RepairTool;
using RepairTool.Deployment;
using RepairTool.Imaging;
using RepairTool.Layering;
using RepairTool.Patching;

var bbportOption = new Option<string?>("--bbport")
{
    Description = "Dossier de bbport (contient Bloodborne.exe). Défaut : bbportDir de local.settings.json, sinon cherché près du jeu de son launcher, puis au-dessus de l'outil.",
};
var gameOption = new Option<string?>("--game")
{
    Description = "Dossier du jeu dumpé (contient dvdroot_ps4). Défaut : gameDir de local.settings.json, sinon celui du launcher bbport, sinon <bbport>\\rom.",
};
var configOption = new Option<string>("--config")
{
    Description = $"Réglages de l'outil (défaut : config\\repair-tool.json à côté de l'exécutable ; absent = {ToolConfig.MaxBullets} balles).",
    DefaultValueFactory = _ => ToolConfig.DefaultPath,
};

var install = new Command("install", "Construit le mod sur les mods chargés au dernier lancement de bbport, puis l'installe.") { bbportOption, gameOption, configOption };
install.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    var installed = BbportInstaller.Install(OpenBbport(result), config, LoadIcon(config));
    Console.WriteLine($"Installé : {installed.Folder} ({installed.FileCount} fichiers, {config.BulletCost} balles par usage)");
    foreach (var warning in installed.Warnings)
    {
        Console.WriteLine($"Attention : {warning}");
    }

    Console.WriteLine("Relance le jeu pour charger le mod.");
}));

var uninstall = new Command("uninstall", "Retire le mod (seulement un dossier créé par cet outil).") { bbportOption, gameOption };
uninstall.SetAction(result => Run(() => Console.WriteLine($"Retiré : {BbportInstaller.Uninstall(OpenBbport(result))}")));

var plan = new Command("plan", "Montre les réglages, les couches du dernier lancement et la base de chaque fichier que le mod construirait.")
{
    bbportOption, gameOption, configOption,
};
plan.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    Console.WriteLine($"Coût : {config.BulletCost} balles de vif-argent par usage");
    var icon = LoadIcon(config);
    Console.WriteLine(icon is null ? "Icône : celle de la Carapace" : $"Icône : {config.IconPath} ({icon.Width}×{icon.Height})");
    var bbport = OpenBbport(result);
    var files = bbport.BaseFiles(BbportInstaller.FolderName);
    Console.WriteLine($"Couches : {string.Join(" < ", files.Layers.Select(l => l.Name))}");
    foreach (var name in bbport.MissingLayers(BbportInstaller.FolderName))
    {
        Console.WriteLine($"Ignorée (dossier absent) : {name}");
    }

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
var build = new Command("build", "Construit le mod depuis le jeu seul, sans les couches de bbport, dans <out>\\RepairTool.") { buildGameOption, outOption, configOption };
build.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    var built = BbportInstaller.Build(GameInstall.Open(result.GetValue(buildGameOption)!), result.GetValue(outOption)!, config, LoadIcon(config));
    Console.WriteLine($"Construit : {built.Folder} ({built.FileCount} fichiers, {config.BulletCost} balles par usage)");
}));

var root = new RootCommand("Bloodborne — outil de chasseur qui répare les armes contre des balles de vif-argent (bbport).") { plan, install, uninstall, build };
return root.Parse(args).Invoke();

// The command line wins over local.settings.json, which wins over detection.
Bbport OpenBbport(ParseResult result)
{
    var settings = LocalSettings.Load(LocalSettings.DefaultPath);
    var bbport = Bbport.Locate(result.GetValue(bbportOption) ?? settings.BbportDir, result.GetValue(gameOption) ?? settings.GameDir, AppContext.BaseDirectory);
    Console.WriteLine($"bbport : {bbport.Root}");
    Console.WriteLine($"Jeu : {bbport.Game.Root}");
    return bbport;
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
    catch (Exception e) when (e is ModException or InvalidOperationException or IOException or Bloodborne.Formats.GameFileFormatException)
    {
        Console.Error.WriteLine($"Erreur : {e.Message}");
        return 1;
    }
}
