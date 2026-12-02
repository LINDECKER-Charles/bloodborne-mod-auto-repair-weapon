using System.Text.Json;

namespace RepairTool.Layering;

/// <summary>
/// The game folders shadPS4 scans: <c>General.install_dirs</c> of <c>%APPDATA%\shadPS4\config.json</c> (its JSON settings,
/// since 2026-03; its Qt launcher reads the same file), disabled ones left out. Read only; a missing or unreadable file
/// lists none. Not read: a portable shadPS4 (<c>user</c> beside its executable) and the <c>config.toml</c> of older versions.
/// </summary>
internal sealed record Shadps4Settings(IReadOnlyList<string> InstallDirs)
{
    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "shadPS4", "config.json");

    public static Shadps4Settings None { get; } = new([]);

    public static Shadps4Settings Load(string path)
    {
        if (!File.Exists(path))
        {
            return None;
        }

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            return json.RootElement.ValueKind == JsonValueKind.Object
                   && json.RootElement.TryGetProperty("General", out var general) && general.ValueKind == JsonValueKind.Object
                   && general.TryGetProperty("install_dirs", out var dirs) && dirs.ValueKind == JsonValueKind.Array
                ? new Shadps4Settings(dirs.EnumerateArray().Select(EnabledPath).OfType<string>().ToList())
                : None;
        }
        catch (JsonException)
        {
            return None;
        }
    }

    /// <summary>An entry is <c>{ "path": "...", "enabled": true }</c>.</summary>
    private static string? EnabledPath(JsonElement entry) =>
        entry.ValueKind == JsonValueKind.Object
        && !(entry.TryGetProperty("enabled", out var enabled) && enabled.ValueKind == JsonValueKind.False)
        && entry.TryGetProperty("path", out var path) && path.ValueKind == JsonValueKind.String
        && path.GetString() is { Length: > 0 } text
            ? text
            : null;
}
