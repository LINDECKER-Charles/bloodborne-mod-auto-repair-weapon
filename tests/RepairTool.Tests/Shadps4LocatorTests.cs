using RepairTool.Layering;

namespace RepairTool.Tests;

public sealed class Shadps4LocatorTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("bb-repair-tool-shadps4-dirs-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Settings_list_the_enabled_game_folders_and_a_missing_file_none()
    {
        var path = Path.Combine(_root, "config.json");
        File.WriteAllText(path, """
            { "General": { "install_dirs": [
              { "path": "D:\\Games", "enabled": true },
              { "path": "E:\\Off", "enabled": false },
              { "path": "F:\\Other" }
            ] } }
            """);

        Assert.Equal([@"D:\Games", @"F:\Other"], Shadps4Settings.Load(path).InstallDirs);
        Assert.Empty(Shadps4Settings.Load(Path.Combine(_root, "absent.json")).InstallDirs);
    }

    [Fact]
    public void Finds_bloodborne_among_the_games_and_skips_the_overlays()
    {
        var bloodborne = Game(true, "library", "PS4", "CUSA03173");
        Game(true, "library", "CUSA03173-UPDATE");
        Game(true, "library", "CUSA03173-mods");
        Game(false, "library", "OtherGame");

        Assert.Equal([bloodborne], Shadps4Locator.Find(Settings("library")));
        Assert.Equal(bloodborne, Shadps4Locator.FindOne(Settings("library")));
    }

    [Fact]
    public void Finding_none_or_several_stops_and_says_how_to_name_the_game()
    {
        Game(true, "one", "CUSA03173");
        Game(true, "one", "CUSA00207");

        Assert.Contains("shadps4GameDir", Assert.Throws<ModException>(() => Shadps4Locator.FindOne(Settings("one"))).Message, StringComparison.Ordinal);
        Assert.Throws<ModException>(() => Shadps4Locator.FindOne(Settings("empty")));
        Assert.Throws<ModException>(() => Shadps4Locator.FindOne(Shadps4Settings.None));
    }

    private Shadps4Settings Settings(string library) => new([Path.Combine(_root, library)]);

    private string Game(bool bloodborne, params string[] parts)
    {
        var dir = Path.Combine([_root, .. parts]);
        Directory.CreateDirectory(Path.Combine(dir, "sce_sys"));
        File.WriteAllBytes(Path.Combine(dir, "sce_sys", "param.sfo"), []);
        File.WriteAllBytes(Path.Combine(dir, "eboot.bin"), []);
        if (bloodborne)
        {
            var param = Path.Combine(dir, "dvdroot_ps4", "param", "gameparam", "gameparam.parambnd.dcx");
            Directory.CreateDirectory(Path.GetDirectoryName(param)!);
            File.WriteAllBytes(param, []);
        }

        return dir;
    }
}
