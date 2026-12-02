using RepairTool.Layering;

namespace RepairTool.Tests;

public sealed class BbportLocatorTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("bb-repair-tool-locate-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Bbport_holding_the_launcher_s_game_is_found()
    {
        var bbport = Bbport("bbport");

        Assert.Equal([bbport], BbportLocator.Find(Folder("bbport", "rom", "CUSA03173"), Folder("tool")));
    }

    [Fact]
    public void Bbport_beside_the_launcher_s_game_is_found()
    {
        var bbport = Bbport("games", "bbport");

        Assert.Equal(bbport, BbportLocator.FindOne(Folder("games", "CUSA03173"), Folder("tool")));
    }

    [Fact]
    public void Bbport_above_the_tool_is_found_without_a_launcher_game()
    {
        var bbport = Bbport("bbport");

        Assert.Equal(bbport, BbportLocator.FindOne(null, Folder("bbport", "tools", "bb-repair-tool")));
    }

    [Fact]
    public void A_folder_without_bbport_s_mod_loader_is_not_bbport()
    {
        File.WriteAllText(Path.Combine(Folder("games", "other"), "Bloodborne.exe"), string.Empty);

        Assert.Empty(BbportLocator.Find(Folder("games", "CUSA03173"), Folder("tool")));
    }

    [Fact]
    public void None_or_several_found_asks_for_the_folder()
    {
        Assert.Throws<ModException>(() => BbportLocator.FindOne(Folder("games", "CUSA03173"), Folder("tool")));

        Bbport("games", "bbport-a");
        Bbport("games", "bbport-b");
        var error = Assert.Throws<ModException>(() => BbportLocator.FindOne(Folder("games", "CUSA03173"), Folder("tool")));
        Assert.Contains("bbport-a", error.Message, StringComparison.Ordinal);
    }

    private string Folder(params string[] parts) => Directory.CreateDirectory(Path.Combine([_root, .. parts])).FullName;

    private string Bbport(params string[] parts)
    {
        var dir = Folder(parts);
        File.WriteAllText(Path.Combine(dir, "Bloodborne.exe"), string.Empty);
        File.WriteAllText(Path.Combine(Folder([.. parts, "scripts"]), "mods.py"), string.Empty);
        return dir;
    }
}
