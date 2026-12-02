using System.Text.Json;

namespace RepairTool;

/// <summary>Machine-specific folders (<c>local.settings.json</c> beside the tool, not versioned); the command line overrides them.</summary>
/// <param name="GameDir">The dumped game (holds <c>dvdroot_ps4</c>).</param>
/// <param name="BbportDir">bbport's folder (holds <c>Bloodborne.exe</c>).</param>
/// <param name="Shadps4GameDir">The game shadPS4 runs (holds <c>eboot.bin</c>), never deduced from <paramref name="GameDir"/>.</param>
internal sealed record LocalSettings(string? GameDir, string? BbportDir, string? Shadps4GameDir)
{
    public static LocalSettings None { get; } = new(null, null, null);

    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "local.settings.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>The file's folders; a missing file, key or empty value means none.</summary>
    /// <exception cref="ModException">The file is not valid JSON.</exception>
    public static LocalSettings Load(string path)
    {
        if (!File.Exists(path))
        {
            return None;
        }

        try
        {
            var read = JsonSerializer.Deserialize<LocalSettings>(File.ReadAllText(path), Options) ?? None;
            return new LocalSettings(Folder(read.GameDir), Folder(read.BbportDir), Folder(read.Shadps4GameDir));
        }
        catch (JsonException e)
        {
            throw new ModException($"{path} n'est pas un JSON valide : {e.Message}", e);
        }
    }

    private static string? Folder(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
