using Bloodborne.Formats;
using RepairTool.Imaging;
using RepairTool.Layering;
using RepairTool.Patching;

namespace RepairTool.Deployment;

internal sealed record InstallResult(string Folder, int FileCount, IReadOnlyList<string> Warnings);

/// <summary>
/// Builds the mod on what bbport loaded at its last start (other mods included) and installs it as one mods folder, or
/// builds it on the game alone into any folder (the ready-to-use form). Only a folder holding this tool's manifest is
/// ever replaced or removed.
/// </summary>
internal static class BbportInstaller
{
    public const string FolderName = "RepairTool";

    public static InstallResult Install(Bbport bbport, ToolConfig config, RgbaImage? icon)
    {
        ArgumentNullException.ThrowIfNull(bbport);
        EnsureNotInOverlay(bbport);
        var target = Path.Combine(bbport.ModsFolder, FolderName);
        var shipped = Write(target, bbport.BaseFiles(FolderName), config, icon);
        var missing = bbport.MissingLayers(FolderName).Select(n => $"« {n} » était chargé au dernier lancement mais son dossier n'existe plus : ignoré.");
        return new InstallResult(target, shipped.Count, [.. missing, .. Warnings(bbport, shipped)]);
    }

    /// <summary>
    /// Builds the mod on <paramref name="game"/> alone, without bbport's layers, into <c>&lt;outDir&gt;\RepairTool</c>: the
    /// folder bbport loads as it is from its <c>mods</c> folder.
    /// </summary>
    public static InstallResult Build(GameInstall game, string outDir, ToolConfig config, RgbaImage? icon)
    {
        ArgumentNullException.ThrowIfNull(game);
        var target = Path.Combine(Path.GetFullPath(outDir), FolderName);
        return new InstallResult(target, Write(target, LayeredFiles.Game(game), config, icon).Count, []);
    }

    public static string Uninstall(Bbport bbport)
    {
        ArgumentNullException.ThrowIfNull(bbport);
        var target = Path.Combine(bbport.ModsFolder, FolderName);
        if (!Directory.Exists(target))
        {
            throw new ModException($"Le mod n'est pas installé dans {bbport.ModsFolder}.");
        }

        if (ModManifest.TryLoad(target) is null)
        {
            throw new ModException($"{target} n'a pas été créé par cet outil : rien n'est supprimé.");
        }

        Directory.Delete(target, recursive: true);
        return target;
    }

    /// <summary>
    /// bbport loads the game's <c>-mods</c> overlay under its mods: a shadPS4 install of this tool there is already active
    /// in bbport, and building again on top of it would add the tool twice.
    /// </summary>
    /// <exception cref="ModException">The overlay holds this tool's install.</exception>
    public static void EnsureNotInOverlay(Bbport bbport)
    {
        ArgumentNullException.ThrowIfNull(bbport);
        if (Shadps4Installer.IsInstalled(bbport.Game.ModsRoot))
        {
            throw new ModException(
                $"Le mod est installé pour shadPS4 dans {bbport.Game.ModsRoot}, que bbport charge aussi : il y est déjà actif. " +
                $"Pour l'installer dans les mods de bbport, retire-le d'abord de là (uninstall shadps4 --game \"{bbport.Game.Root}\").");
        }
    }

    /// <summary>Builds the mod on <paramref name="files"/> and puts it, with its manifest, in place of <paramref name="target"/>.</summary>
    /// <returns>The game paths of the mod's files.</returns>
    private static IReadOnlyCollection<string> Write(string target, LayeredFiles files, ToolConfig config, RgbaImage? icon)
    {
        if (Directory.Exists(target) && ModManifest.TryLoad(target) is null)
        {
            throw new ModException($"{target} existe et n'a pas été créé par cet outil : renomme-le d'abord.");
        }

        var mod = ModPatcher.Build(files, config, icon);
        var manifest = ModManifest.Describe(mod, files);

        var staging = target + ".installing";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        foreach (var (path, data) in mod)
        {
            var file = new Layer(FolderName, staging).File(path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file, data);
        }

        File.WriteAllText(Path.Combine(staging, ModManifest.FileName), manifest.Serialize());
        if (Directory.Exists(target))
        {
            Directory.Delete(target, recursive: true);
        }

        Directory.Move(staging, target);
        return [.. mod.Keys];
    }

    /// <summary>Layers loaded after this mod at the last start: they would win over its files.</summary>
    private static List<string> Warnings(Bbport bbport, IEnumerable<string> shipped)
    {
        var order = Bbport.LoadedLayers(bbport.ReadLastRunLog());
        var own = order.ToList().FindIndex(n => string.Equals(n, FolderName, StringComparison.OrdinalIgnoreCase));
        if (own < 0)
        {
            return [];
        }

        var after = order.Skip(own + 1).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var files = bbport.BaseFiles(FolderName);
        return [.. shipped
            .Select(path => (path, layer: files.Source(path)?.Name))
            .Where(x => x.layer is not null && after.Contains(x.layer))
            .Select(x => $"{x.path} : « {x.layer} » est chargé après ce mod et le remplace. Place {FolderName} en dernier dans « Mods & patches ».")];
    }
}
