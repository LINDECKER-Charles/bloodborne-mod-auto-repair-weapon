using Bloodborne.Formats;
using RepairTool.Patching;

namespace RepairTool.Layering;

/// <summary>One folder holding a <c>dvdroot_ps4</c>: the game, its update, or an overlay (bbport layer, mod).</summary>
/// <param name="Hidden">Game paths this layer does not provide, though its folder has them (this tool's own files).</param>
internal sealed record Layer(string Name, string Root, IReadOnlySet<string>? Hidden = null)
{
    public string File(string gamePath) =>
        Path.Combine(Root, GamePaths.DataFolder, gamePath.Replace('/', Path.DirectorySeparatorChar));

    public bool Holds(string gamePath) => Hidden?.Contains(gamePath) != true && System.IO.File.Exists(File(gamePath));
}

/// <summary>Game files read through a stack of layers, bottom first: the last layer holding a file wins, as in bbport.</summary>
internal sealed class LayeredFiles : IBaseFiles
{
    private readonly IReadOnlyList<Layer> _layers;

    /// <param name="layers">Bottom first; the first one is the game.</param>
    public LayeredFiles(IReadOnlyList<Layer> layers)
    {
        ArgumentNullException.ThrowIfNull(layers);
        ArgumentOutOfRangeException.ThrowIfZero(layers.Count);
        _layers = layers;
        Languages = [.. layers
            .Select(l => Path.Combine(l.Root, GamePaths.DataFolder, "msg"))
            .Where(Directory.Exists)
            .SelectMany(Directory.EnumerateDirectories)
            .Select(Path.GetFileName)
            .OfType<string>()
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)];
    }

    public static LayeredFiles Game(GameInstall game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new LayeredFiles([new Layer("game", game.Root), .. game.UpdateRoot is null ? [] : new[] { new Layer("update", game.UpdateRoot) }]);
    }

    public IReadOnlyList<string> Languages { get; }

    public IReadOnlyList<Layer> Layers => _layers;

    public bool Exists(string gamePath) => Source(gamePath) is not null;

    public byte[] Read(string gamePath) =>
        File.ReadAllBytes(Source(gamePath)?.File(gamePath) ?? throw new FileNotFoundException($"{gamePath} is in no layer."));

    /// <summary>The layer the game loads <paramref name="gamePath"/> from, if any.</summary>
    public Layer? Source(string gamePath) => _layers.LastOrDefault(l => l.Holds(gamePath));
}
