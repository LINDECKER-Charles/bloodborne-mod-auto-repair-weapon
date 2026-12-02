using System.Text.Json;

namespace RepairTool;

/// <summary>The player's settings (<c>config/repair-tool.json</c>, beside the tool).</summary>
/// <param name="BulletCost">Quicksilver Bullets per use.</param>
/// <param name="IconPath">The tool's icon (PNG), absolute; null keeps the template's icon.</param>
internal sealed record ToolConfig(int BulletCost, string? IconPath = null)
{
    public const int MinBullets = 4;
    public const int MaxBullets = 6;

    public static ToolConfig Default { get; } = new(MaxBullets);

    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "config", "repair-tool.json");

    private static readonly JsonDocumentOptions Options = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    /// <summary>The file's settings; a missing file or key means the default. The icon path is relative to the file.</summary>
    /// <exception cref="ModException">The file is not valid JSON, or a value is out of range.</exception>
    public static ToolConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            return Default;
        }

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path), Options);
            return new ToolConfig(Bullets(json.RootElement, path), Icon(json.RootElement, path));
        }
        catch (JsonException e)
        {
            throw new ModException($"{path} n'est pas un JSON valide : {e.Message}", e);
        }
    }

    private static int Bullets(JsonElement root, string path)
    {
        if (!root.TryGetProperty("bulletCost", out var cost))
        {
            return Default.BulletCost;
        }

        return cost.ValueKind == JsonValueKind.Number && cost.TryGetInt32(out var bullets) && bullets is >= MinBullets and <= MaxBullets
            ? bullets
            : throw new ModException($"{path} : bulletCost vaut {cost}, il faut un nombre entier de {MinBullets} à {MaxBullets}.");
    }

    private static string? Icon(JsonElement root, string path)
    {
        if (!root.TryGetProperty("icon", out var icon) || icon.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return icon.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(icon.GetString())
            ? Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, icon.GetString()!))
            : throw new ModException($"{path} : icon vaut {icon}, il faut le chemin d'une image PNG (ou null).");
    }
}
