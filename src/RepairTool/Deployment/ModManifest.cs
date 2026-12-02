using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using RepairTool.Layering;

namespace RepairTool.Deployment;

/// <summary>
/// A file the mod ships, and the base file it was built from (layer and hash), to tell when it is stale. A file the mod
/// adds to the game has no base.
/// </summary>
internal sealed record ManifestFile(string GamePath, string Sha256, string? BaseLayer, string? BaseSha256);

/// <summary>Written beside the mod's <c>dvdroot_ps4</c> (bbport ignores it): proves the folder is this tool's.</summary>
internal sealed record ModManifest(string Tool, string Version, DateTimeOffset BuiltAt, IReadOnlyList<ManifestFile> Files)
{
    public const string FileName = "repair-tool.json";

    public const string ToolName = "bb-repair-tool";

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public static string Hash(ReadOnlySpan<byte> data) => Convert.ToHexStringLower(SHA256.HashData(data));

    /// <summary>The manifest of <paramref name="mod"/>, each file with the layer of <paramref name="files"/> it was built on.</summary>
    public static ModManifest Describe(IReadOnlyDictionary<string, byte[]> mod, LayeredFiles files)
    {
        ArgumentNullException.ThrowIfNull(mod);
        ArgumentNullException.ThrowIfNull(files);
        return new ModManifest(ToolName, ToolVersion, DateTimeOffset.Now,
        [
            .. mod.OrderBy(f => f.Key, StringComparer.Ordinal).Select(f => files.Source(f.Key) is { } layer
                ? new ManifestFile(f.Key, Hash(f.Value), layer.Name, Hash(files.Read(f.Key)))
                : new ManifestFile(f.Key, Hash(f.Value), null, null)),
        ]);
    }

    /// <summary>The file recorded for <paramref name="gamePath"/>, if any.</summary>
    public ManifestFile? FileFor(string gamePath) =>
        Files.FirstOrDefault(f => string.Equals(f.GamePath, gamePath, StringComparison.OrdinalIgnoreCase));

    private static string ToolVersion =>
        typeof(ModManifest).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "?";

    public static ModManifest? TryLoad(string folder)
    {
        var path = Path.Combine(folder, FileName);
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ModManifest>(File.ReadAllText(path), Json) is { Tool: ToolName } manifest ? manifest : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public string Serialize() => JsonSerializer.Serialize(this, Json);
}
