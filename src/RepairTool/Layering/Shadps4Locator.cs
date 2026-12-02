using Bloodborne.Formats;

namespace RepairTool.Layering;

/// <summary>
/// Bloodborne among the games shadPS4 lists, scanned as its launcher does (shadps4-qtlauncher, game_info.cpp): under each
/// game folder of <see cref="Shadps4Settings"/>, a folder holding <c>sce_sys/param.sfo</c> and <c>eboot.bin</c> is a game
/// and any other is searched in turn, five levels at most; <c>-UPDATE</c>, <c>-patch</c> and <c>-mods</c> are skipped. A
/// game is Bloodborne when its <c>dvdroot_ps4</c> holds the game's params. Never deduced from bbport's launcher: bbport
/// loads <c>&lt;game&gt;-mods</c> too, so an install there would also be active in bbport.
/// </summary>
internal static class Shadps4Locator
{
    private const int MaxDepth = 5;

    private const string Hint =
        "Glisse le dossier du jeu lancé par shadPS4 (celui qui contient eboot.bin) sur le fichier .cmd, ou indique --game, ou \"shadps4GameDir\" dans local.settings.json.";

    private static readonly string[] OverlaySuffixes = ["-UPDATE", "-patch", "-mods"];
    private static readonly EnumerationOptions Listing = new() { IgnoreInaccessible = true };

    /// <summary>The Bloodborne folders among shadPS4's games, each once.</summary>
    public static IReadOnlyList<string> Find(Shadps4Settings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return [.. settings.InstallDirs
            .SelectMany(dir => Games(dir, depth: 0))
            .Select(dir => Path.TrimEndingDirectorySeparator(Path.GetFullPath(dir)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(IsBloodborne)];
    }

    /// <summary>The one Bloodborne folder <see cref="Find"/> gives.</summary>
    /// <exception cref="ModException">None was found, or several.</exception>
    public static string FindOne(Shadps4Settings settings)
    {
        var found = Find(settings);
        return found switch
        {
            [var one] => one,
            [] => throw new ModException($"Jeu de shadPS4 introuvable ({Searched(settings)}). {Hint}"),
            _ => throw new ModException($"Plusieurs jeux Bloodborne dans shadPS4 : {string.Join(", ", found)}. {Hint}"),
        };
    }

    private static string Searched(Shadps4Settings settings) =>
        settings.InstallDirs.Count > 0
            ? $"cherché dans {string.Join(" ; ", settings.InstallDirs)}, les dossiers de jeux de {Shadps4Settings.DefaultPath}"
            : $"aucun dossier de jeux dans {Shadps4Settings.DefaultPath}";

    private static IEnumerable<string> Games(string dir, int depth)
    {
        if (depth >= MaxDepth || !Directory.Exists(dir))
        {
            yield break;
        }

        foreach (var entry in Directory.EnumerateDirectories(dir, "*", Listing))
        {
            if (OverlaySuffixes.Any(suffix => entry.EndsWith(suffix, StringComparison.Ordinal)))
            {
                continue;
            }

            if (IsGame(entry))
            {
                yield return entry;
                continue;
            }

            foreach (var game in Games(entry, depth + 1))
            {
                yield return game;
            }
        }
    }

    private static bool IsGame(string dir) =>
        File.Exists(Path.Combine(dir, "sce_sys", "param.sfo")) && File.Exists(Path.Combine(dir, "eboot.bin"));

    private static bool IsBloodborne(string game) => new Layer("game", game).Holds(GamePaths.GameParam);
}
