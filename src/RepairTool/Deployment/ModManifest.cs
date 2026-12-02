using System.Security.Cryptography;
using System.Text.Json;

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
