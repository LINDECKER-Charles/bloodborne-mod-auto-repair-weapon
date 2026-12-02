namespace RepairTool.Layering;

/// <summary>
/// bbport is an archive unpacked anywhere and records no location of its own. Its launcher records the game it plays,
/// which usually lies inside or beside it: the game folder's ancestors and siblings are looked at (one folder listed,
/// never a drive), then the folders above this tool, for a release unpacked inside bbport.
/// </summary>
internal static class BbportLocator
{
    private const string Hint =
        "Glisse ton dossier bbport (celui qui contient Bloodborne.exe) sur le fichier .cmd, ou indique --bbport, ou \"bbportDir\" dans local.settings.json.";

    private static readonly EnumerationOptions Listing = new() { IgnoreInaccessible = true };

    /// <summary>A bbport folder: its launcher and the script that loads its mods.</summary>
    public static bool IsBbport(string dir) =>
        File.Exists(Path.Combine(dir, "Bloodborne.exe")) && File.Exists(Path.Combine(dir, "scripts", "mods.py"));

    /// <summary>The bbport folders found, nearest to the launcher's game first, each once.</summary>
    /// <param name="launcherGameDir">The game bbport's launcher plays, if it has one.</param>
    /// <param name="toolDirectory">The folder of this tool's executable.</param>
    public static IReadOnlyList<string> Find(string? launcherGameDir, string toolDirectory)
    {
        var nearGame = launcherGameDir is null ? [] : Ancestors(launcherGameDir).Concat(Siblings(launcherGameDir));
        return [.. nearGame.Concat(Ancestors(toolDirectory)).Distinct(StringComparer.OrdinalIgnoreCase).Where(IsBbport)];
    }

    /// <summary>The one bbport folder <see cref="Find"/> gives.</summary>
    /// <exception cref="ModException">None was found, or several.</exception>
    public static string FindOne(string? launcherGameDir, string toolDirectory)
    {
        var found = Find(launcherGameDir, toolDirectory);
        return found switch
        {
            [var one] => one,
            [] => throw new ModException($"bbport introuvable ({Searched(launcherGameDir)}). {Hint}"),
            _ => throw new ModException($"Plusieurs dossiers bbport trouvés : {string.Join(", ", found)}. {Hint}"),
        };
    }

    private static string Searched(string? launcherGameDir) =>
        launcherGameDir is null
            ? "son launcher n'a pas encore de jeu, et l'outil n'est pas dans un dossier bbport"
            : $"cherché près de {launcherGameDir}, le jeu de son launcher, et au-dessus de l'outil";

    private static IEnumerable<string> Ancestors(string dir)
    {
        for (var folder = new DirectoryInfo(Normalize(dir)); folder is not null; folder = folder.Parent)
        {
            yield return Normalize(folder.FullName);
        }
    }

    private static IEnumerable<string> Siblings(string dir) =>
        Path.GetDirectoryName(Normalize(dir)) is { } parent && Directory.Exists(parent)
            ? Directory.EnumerateDirectories(parent, "*", Listing).Select(Normalize)
            : [];

    private static string Normalize(string dir) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(dir));
}
