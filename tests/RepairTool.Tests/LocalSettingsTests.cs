namespace RepairTool.Tests;

public sealed class LocalSettingsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("bb-repair-tool-settings-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Folders_are_read_with_comments_and_empty_values_mean_none()
    {
        var settings = LocalSettings.Load(Write("""
            {
              // comment
              "gameDir": "D:\\Games\\CUSA03173",
              "bbportDir": "  ",
              "shadps4GameDir": "E:\\shadPS4\\CUSA03173",
            }
            """));

        Assert.Equal(new LocalSettings(@"D:\Games\CUSA03173", null, @"E:\shadPS4\CUSA03173"), settings);
    }

    [Fact]
    public void A_missing_file_means_none() => Assert.Equal(LocalSettings.None, LocalSettings.Load(Path.Combine(_folder, "absent.json")));

    [Fact]
    public void Invalid_json_is_refused() => Assert.Throws<ModException>(() => LocalSettings.Load(Write("{ \"gameDir\": ")));

    [Fact]
    public void The_shipped_example_is_valid_and_names_no_folder() =>
        Assert.Equal(LocalSettings.None, LocalSettings.Load(Path.Combine(RepositoryRoot(), "local.settings.example.json")));

    private string Write(string json)
    {
        var path = Path.Combine(_folder, Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, json);
        return path;
    }

    private static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "BloodborneRepairTool.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("BloodborneRepairTool.slnx not found above the tests.");
    }
}
