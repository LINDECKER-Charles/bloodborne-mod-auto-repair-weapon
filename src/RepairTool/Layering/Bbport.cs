using System.Text.Json;
using System.Text.RegularExpressions;
using Bloodborne.Formats;

namespace RepairTool.Layering;

/// <summary>
/// A bbport install: the game it plays, its mods folder and the layers its last start loaded. Only the path keys of
/// the launcher's settings are read: that file also holds online credentials.
/// </summary>
internal sealed partial class Bbport
{
    private Bbport(string root, GameInstall game, string modsFolder, string userFolder)
    {
        Root = root;
        Game = game;
        ModsFolder = modsFolder;
        UserFolder = userFolder;
    }

    public string Root { get; }

    public GameInstall Game { get; }

    public string ModsFolder { get; }

    public string UserFolder { get; }

    public string LastRunLog => Path.Combine(UserFolder, "last_run.log");

    public static string LauncherSettingsPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "bbport-launcher", "settings.json");

    /// <summary>The game bbport's launcher plays, if it has one.</summary>
    public static string? LauncherGameDir() => LauncherPaths(LauncherSettingsPath).GetValueOrDefault("game_dir");

    /// <param name="root">bbport's folder (Bloodborne.exe, scripts\mods.py).</param>
    /// <param name="gameDir">The game, by default the launcher's, else <c>&lt;bbport&gt;\rom</c>.</param>
    public static Bbport Open(string root, string? gameDir) => Open(root, gameDir, LauncherPaths(LauncherSettingsPath));

    /// <summary>Opens <paramref name="root"/>, or else the one bbport folder <see cref="BbportLocator"/> finds.</summary>
    /// <param name="toolDirectory">The folder of this tool's executable.</param>
    /// <exception cref="ModException">No folder was named, and none or several were found.</exception>
    public static Bbport Locate(string? root, string? gameDir, string toolDirectory)
    {
        var settings = LauncherPaths(LauncherSettingsPath);
        return Open(root ?? BbportLocator.FindOne(settings.GetValueOrDefault("game_dir"), toolDirectory), gameDir, settings);
    }

    private static Bbport Open(string root, string? gameDir, Dictionary<string, string> settings)
    {
        root = Path.GetFullPath(root);
        if (!BbportLocator.IsBbport(root))
        {
            throw new ModException($"{root} n'est pas un dossier bbport (Bloodborne.exe et scripts\\mods.py attendus).");
        }

        return new Bbport(
            root,
            GameInstall.Open(gameDir ?? settings.GetValueOrDefault("game_dir") ?? Path.Combine(root, "rom")),
            settings.GetValueOrDefault("mods_dir") ?? Path.Combine(root, "mods"),
            settings.GetValueOrDefault("user_dir") ?? Path.Combine(root, "user"));
    }

    /// <summary>
    /// The layers the last start loaded, bottom first, without <paramref name="ownFolder"/>: the game, bbport's
    /// generated layers, <c>&lt;game&gt;-mods</c> and the enabled mods in their order, as <c>last_run.log</c> lists them.
    /// </summary>
    public LayeredFiles BaseFiles(string ownFolder) =>
        new([.. LayeredFiles.Game(Game).Layers, .. OtherLayers(ownFolder).Select(Locate).OfType<Layer>()]);

    /// <summary>Layers of the last start whose folder is gone (a mod removed since): the next start will not load them.</summary>
    public IReadOnlyList<string> MissingLayers(string ownFolder) => [.. OtherLayers(ownFolder).Where(n => Locate(n) is null)];

    /// <summary>The log of the last start, readable while the game runs and writes it.</summary>
    public IEnumerable<string> ReadLastRunLog()
    {
        using var reader = new StreamReader(new FileStream(LastRunLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
        while (reader.ReadLine() is { } line)
        {
            yield return line;
        }
    }

    /// <summary>Layer names from the log's <c>Mods: &lt;name&gt;: &lt;n&gt; files</c> lines, in load order.</summary>
    public static IReadOnlyList<string> LoadedLayers(IEnumerable<string> logLines) =>
        [.. logLines.Select(line => LayerLine().Match(line)).Where(m => m.Success).Select(m => m.Groups["name"].Value)];

    private IEnumerable<string> OtherLayers(string ownFolder)
    {
        if (!File.Exists(LastRunLog))
        {
            throw new ModException($"{LastRunLog} est absent : lance le jeu une fois sous bbport, pour que l'outil voie les mods chargés.");
        }

        return LoadedLayers(ReadLastRunLog()).Where(n => !string.Equals(n, ownFolder, StringComparison.OrdinalIgnoreCase));
    }

    private Layer? Locate(string name)
    {
        string[] candidates = [Path.Combine(Root, "out", name), Path.Combine(ModsFolder, name)];
        if (string.Equals(name, Path.GetFileName(Game.ModsRoot), StringComparison.OrdinalIgnoreCase))
        {
            candidates = [Game.ModsRoot];
        }

        var found = candidates.FirstOrDefault(Directory.Exists);
        if (found is null)
        {
            return null;
        }

        return Directory.Exists(Path.Combine(found, GamePaths.DataFolder))
            ? new Layer(name, found)
            : throw new ModException($"Couche « {name} » sans dossier {GamePaths.DataFolder} direct dans {found} : disposition non prise en charge.");
    }

    private static Dictionary<string, string> LauncherPaths(string path)
    {
        var paths = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!File.Exists(path))
        {
            return paths;
        }

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            foreach (var key in new[] { "game_dir", "mods_dir", "user_dir" })
            {
                if (json.RootElement.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text)
                {
                    paths[key] = text;
                }
            }
        }
        catch (JsonException)
        {
            // An unreadable file means the launcher's defaults.
        }

        return paths;
    }

    [GeneratedRegex(@"^Mods: (?<name>[^:\\/]+): \d+ files$")]
    private static partial Regex LayerLine();
}
