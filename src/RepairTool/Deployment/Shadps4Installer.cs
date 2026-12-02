using Bloodborne.Formats;
using RepairTool.Imaging;
using RepairTool.Layering;
using RepairTool.Patching;

namespace RepairTool.Deployment;

/// <summary>
/// shadPS4 reads every <c>/app0</c> file from <c>&lt;game&gt;-mods</c> first, then <c>-UPDATE</c> (or <c>-patch</c>), then
/// the game. That overlay is one folder shared by every mod, so the mod's files are written into it one by one and
/// recorded in <c>.repair-tool</c>. A file another mod put there is the one the game loads: the mod is built on it, and a
/// copy is kept in <c>.repair-tool\base</c> and put back on uninstall. A recorded file whose hash changed since belongs to
/// someone else: then nothing is changed.
/// </summary>
internal static class Shadps4Installer
{
    public const string StateFolder = ".repair-tool";

    private const string KeptFolder = "base";

    /// <summary>The overlay holds this tool's install.</summary>
    public static bool IsInstalled(string overlay) => ModManifest.TryLoad(StatePath(Folder(overlay))) is not null;

    /// <summary>
    /// The files the game loads, bottom first: the game, its update, the overlay's files from other mods, and the copies
    /// kept of those this tool replaced. The overlay's files written by this tool are never a base.
    /// </summary>
    public static LayeredFiles BaseFiles(GameInstall game, string overlay)
    {
        ArgumentNullException.ThrowIfNull(game);
        overlay = Folder(overlay);
        return BaseFiles(game, overlay, Recorded(overlay));
    }

    /// <param name="overlay">The game's <c>-mods</c> folder (<see cref="GameInstall.ModsRoot"/>), created if missing.</param>
    public static InstallResult Install(GameInstall game, string overlay, ToolConfig config, RgbaImage? icon)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(config);
        overlay = Folder(overlay);
        var previous = Recorded(overlay);
        EnsureUnchanged(overlay, previous);

        var files = BaseFiles(game, overlay, previous);
        var mod = ModPatcher.Build(files, config, icon);
        var manifest = ModManifest.Describe(mod, files);
        var others = Others(overlay, previous);
        var built = new List<string>();
        foreach (var path in mod.Keys.Order(StringComparer.Ordinal))
        {
            if (files.Source(path) is { } source && source.Name == others.Name)
            {
                built.Add(path);
                if (source.Root == overlay)
                {
                    Copy(others.File(path), Kept(overlay).File(path));
                }
            }
        }

        foreach (var stale in previous?.Files.Where(f => !mod.ContainsKey(f.GamePath)) ?? [])
        {
            Release(overlay, stale.GamePath);
        }

        Directory.CreateDirectory(StatePath(overlay));
        Write(Path.Combine(StatePath(overlay), ModManifest.FileName), System.Text.Encoding.UTF8.GetBytes(manifest.Serialize()));
        foreach (var (path, data) in mod)
        {
            Write(others.File(path), data);
        }

        return new InstallResult(overlay, mod.Count,
        [
            .. built.Select(path => $"{path} : construit sur le fichier d'un autre mod de {overlay}, gardé dans {StateFolder} et remis en place à la désinstallation."),
        ]);
    }

    /// <returns>The overlay the mod was removed from.</returns>
    public static string Uninstall(string overlay)
    {
        overlay = Folder(overlay);
        var installed = Recorded(overlay) ?? throw new ModException($"Le mod n'est pas installé dans {overlay}.");
        EnsureUnchanged(overlay, installed);
        foreach (var file in installed.Files)
        {
            Release(overlay, file.GamePath);
        }

        Directory.Delete(StatePath(overlay), recursive: true);
        RemoveEmptyFolders(Path.Combine(overlay, GamePaths.DataFolder), overlay);
        RemoveEmptyFolders(overlay, overlay);
        return overlay;
    }

    private static string Folder(string overlay) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(overlay));

    private static string StatePath(string overlay) => Path.Combine(overlay, StateFolder);

    /// <summary>The copies kept of other mods' files: same layer name as the overlay they come from.</summary>
    private static Layer Kept(string overlay) => new(Path.GetFileName(overlay), Path.Combine(StatePath(overlay), KeptFolder));

    /// <summary>The overlay's files from other mods: those this tool recorded are left out.</summary>
    private static Layer Others(string overlay, ModManifest? recorded) =>
        new(Path.GetFileName(overlay), overlay,
            recorded?.Files.Select(f => f.GamePath).ToHashSet(StringComparer.OrdinalIgnoreCase));

    private static LayeredFiles BaseFiles(GameInstall game, string overlay, ModManifest? recorded) =>
        new([.. LayeredFiles.Game(game).Layers, Others(overlay, recorded), Kept(overlay)]);

    /// <exception cref="ModException">The state folder exists without a manifest of this tool.</exception>
    private static ModManifest? Recorded(string overlay)
    {
        var state = StatePath(overlay);
        return ModManifest.TryLoad(state)
               ?? (Directory.Exists(state) ? throw new ModException($"{state} n'a pas de manifeste lisible de cet outil : rien n'est changé.") : null);
    }

    /// <exception cref="ModException">A file this tool wrote was replaced since.</exception>
    private static void EnsureUnchanged(string overlay, ModManifest? recorded)
    {
        var layer = new Layer(Path.GetFileName(overlay), overlay);
        var replaced = recorded?.Files
            .Select(f => (File: layer.File(f.GamePath), f.Sha256))
            .Where(f => File.Exists(f.File) && ModManifest.Hash(File.ReadAllBytes(f.File)) != f.Sha256)
            .Select(f => f.File)
            .ToList() ?? [];
        if (replaced.Count > 0)
        {
            throw new ModException(
                $"{string.Join(", ", replaced)} : remplacé depuis l'installation de cet outil (un autre mod ?), rien n'est changé. " +
                "Retire d'abord l'autre mod, ou supprime ce fichier.");
        }
    }

    /// <summary>Takes a file of this tool out: the kept copy goes back, or the path is left to the game.</summary>
    private static void Release(string overlay, string gamePath)
    {
        var target = new Layer(Path.GetFileName(overlay), overlay).File(gamePath);
        var kept = Kept(overlay).File(gamePath);
        if (File.Exists(kept))
        {
            File.Move(kept, target, overwrite: true);
            RemoveEmptyFolders(Path.GetDirectoryName(kept)!, StatePath(overlay));
        }
        else if (File.Exists(target))
        {
            File.Delete(target);
            RemoveEmptyFolders(Path.GetDirectoryName(target)!, overlay);
        }
    }

    /// <summary>Written beside, then moved in place: a crash never leaves half a file.</summary>
    private static void Write(string path, byte[] data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var staging = path + ".installing";
        File.WriteAllBytes(staging, data);
        File.Move(staging, path, overwrite: true);
    }

    private static void Copy(string source, string target) => Write(target, File.ReadAllBytes(source));

    /// <summary>Empty folders from <paramref name="folder"/> up to <paramref name="root"/>, both included.</summary>
    private static void RemoveEmptyFolders(string folder, string root)
    {
        var top = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        for (var dir = new DirectoryInfo(folder);
             dir is { Exists: true } && dir.FullName.StartsWith(top, StringComparison.OrdinalIgnoreCase);
             dir = dir.Parent)
        {
            if (dir.EnumerateFileSystemInfos().Any())
            {
                return;
            }

            dir.Delete();
        }
    }
}
