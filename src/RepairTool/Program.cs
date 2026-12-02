using System.CommandLine;
using RepairTool;
using RepairTool.Deployment;
using RepairTool.Imaging;
using RepairTool.Layering;
using RepairTool.Patching;

var bbportOption = new Option<string>("--bbport") { Description = "Dossier de bbport (contient Bloodborne.exe).", Required = true };
var gameOption = new Option<string?>("--game") { Description = "Dossier du jeu (défaut : celui du launcher bbport, sinon <bbport>\\rom)." };
var configOption = new Option<string>("--config")
{
    Description = $"Réglages de l'outil (défaut : config\\repair-tool.json à côté de l'exécutable ; absent = {ToolConfig.MaxBullets} balles).",
    DefaultValueFactory = _ => ToolConfig.DefaultPath,
};

var install = new Command("install", "Construit le mod sur les mods chargés au dernier lancement de bbport, puis l'installe.") { bbportOption, gameOption, configOption };
install.SetAction(result => Run(() =>
{
    var config = ToolConfig.Load(result.GetValue(configOption)!);
    var bbport = Bbport.Open(result.GetValue(bbportOption)!, result.GetValue(gameOption));
    var installed = BbportInstaller.Install(bbport, config, LoadIcon(config));
    Console.WriteLine($"Installé : {installed.Folder} ({installed.FileCount} fichiers, {config.BulletCost} balles par usage)");
    foreach (var warning in installed.Warnings)
    {
        Console.WriteLine($"Attention : {warning}");
    }

    Console.WriteLine("Relance le jeu pour charger le mod.");
}));

var uninstall = new Command("uninstall", "Retire le mod (seulement un dossier créé par cet outil).") { bbportOption, gameOption };
uninstall.SetAction(result => Run(() =>
    Console.WriteLine($"Retiré : {BbportInstaller.Uninstall(Bbport.Open(result.GetValue(bbportOption)!, result.GetValue(gameOption)))}")));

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
    var bbport = Bbport.Open(result.GetValue(bbportOption)!, result.GetValue(gameOption));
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

var root = new RootCommand("Bloodborne — outil de chasseur qui répare les armes contre des balles de vif-argent (bbport).") { plan, install, uninstall };
return root.Parse(args).Invoke();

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
