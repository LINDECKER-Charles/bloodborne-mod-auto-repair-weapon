using RepairTool.Deployment;
using RepairTool.Layering;

namespace RepairTool.Tests;

public class BbportTests
{
    [Fact]
    public void Loaded_layers_are_the_log_lines_that_count_files_in_load_order()
    {
        string[] log =
        [
            "bbport 1.9.8.6",
            "Mods: quit_text: 26 files",
            @"Mods: dvdroot_ps4\msg\engus\menu.msgbnd.dcx: quit_text -> rebirth",
            "Mods: rebirth: 47 files",
            "Mods: AutoRefillFromStorage: 1 files",
            "Mods: 74 game files replaced, 3 added",
        ];

        Assert.Equal(["quit_text", "rebirth", "AutoRefillFromStorage"], Bbport.LoadedLayers(log));
    }
}

public sealed class BbportOverlayTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("bb-repair-tool-overlay-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void A_shadps4_install_in_the_game_overlay_blocks_the_bbport_install()
    {
        var bbportDir = Path.Combine(_root, "bbport");
        Directory.CreateDirectory(Path.Combine(bbportDir, "scripts"));
        File.WriteAllBytes(Path.Combine(bbportDir, "Bloodborne.exe"), []);
        File.WriteAllBytes(Path.Combine(bbportDir, "scripts", "mods.py"), []);
        var game = Path.Combine(_root, "rom");
        Directory.CreateDirectory(Path.Combine(game, "dvdroot_ps4"));
        var bbport = Bbport.Open(bbportDir, game);

        BbportInstaller.EnsureNotInOverlay(bbport);
        var state = Path.Combine(bbport.Game.ModsRoot, Shadps4Installer.StateFolder);
        Directory.CreateDirectory(state);
        File.WriteAllText(Path.Combine(state, ModManifest.FileName),
            new ModManifest(ModManifest.ToolName, "1.0.0", DateTimeOffset.UnixEpoch, []).Serialize());

        var refused = Assert.Throws<ModException>(() => BbportInstaller.EnsureNotInOverlay(bbport));
        Assert.Contains("uninstall shadps4", refused.Message, StringComparison.Ordinal);
    }
}
