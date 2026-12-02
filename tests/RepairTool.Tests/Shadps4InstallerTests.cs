using Bloodborne.Formats;
using Bloodborne.Tests;
using RepairTool.Deployment;
using RepairTool.Imaging;
using RepairTool.Layering;

namespace RepairTool.Tests;

/// <summary>On the test game, with a temporary folder as its <c>-mods</c> overlay: the dump is only read.</summary>
public sealed class Shadps4InstallerTests : IDisposable
{
    private const string Texts = "msg/engus/item.msgbnd.dcx";

    private readonly string _overlay = Path.Combine(Directory.CreateTempSubdirectory("bb-repair-tool-shadps4-").FullName, "game-mods");

    public void Dispose() => Directory.Delete(Path.GetDirectoryName(_overlay)!, recursive: true);

    private Layer Overlay => new("game-mods", _overlay);

    [Fact]
    public void Install_writes_the_mod_and_its_record_and_again_gives_the_same_files()
    {
        var game = TestGame.Require();

        var first = Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon: null);
        var files = Snapshot();
        var again = Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon: null);

        Assert.Equal(first.FileCount, again.FileCount);
        Assert.Equal(files, Snapshot());
        Assert.Empty(again.Warnings);
        Assert.True(Shadps4Installer.IsInstalled(_overlay));
        var manifest = ModManifest.TryLoad(Path.Combine(_overlay, Shadps4Installer.StateFolder))!;
        Assert.Equal(first.FileCount, manifest.Files.Count);
        Assert.All(manifest.Files, file =>
        {
            Assert.Equal("game", file.BaseLayer);
            Assert.Equal(file.Sha256, ModManifest.Hash(File.ReadAllBytes(Overlay.File(file.GamePath))));
        });
    }

    [Fact]
    public void A_file_of_another_mod_is_built_upon_kept_and_put_back_on_uninstall()
    {
        var game = TestGame.Require();
        var other = File.ReadAllBytes(game.Resolve("msg/enggb/item.msgbnd.dcx"));
        Directory.CreateDirectory(Path.GetDirectoryName(Overlay.File(Texts))!);
        File.WriteAllBytes(Overlay.File(Texts), other);
        File.WriteAllText(Path.Combine(_overlay, "other-mod.txt"), "another mod's note");

        var installed = Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon: null);
        var built = ModManifest.TryLoad(Path.Combine(_overlay, Shadps4Installer.StateFolder))!.FileFor(Texts)!;
        var output = File.ReadAllBytes(Overlay.File(Texts));
        Shadps4Installer.Install(game, _overlay, new ToolConfig(4), icon: null);
        var rebuilt = ModManifest.TryLoad(Path.Combine(_overlay, Shadps4Installer.StateFolder))!.FileFor(Texts)!;

        Assert.Contains(installed.Warnings, warning => warning.StartsWith(Texts, StringComparison.Ordinal));
        Assert.Equal(("game-mods", ModManifest.Hash(other)), (built.BaseLayer, built.BaseSha256));
        Assert.Equal(built.BaseSha256, rebuilt.BaseSha256);
        Assert.NotEqual(other, output);

        Shadps4Installer.Uninstall(_overlay);

        Assert.Equal(other, File.ReadAllBytes(Overlay.File(Texts)));
        Assert.False(Shadps4Installer.IsInstalled(_overlay));
        Assert.Equal(
            ["dvdroot_ps4/msg/engus/item.msgbnd.dcx", "other-mod.txt"],
            Directory.EnumerateFiles(_overlay, "*", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(_overlay, f).Replace('\\', '/')).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void A_file_no_longer_built_is_taken_out_and_the_last_uninstall_removes_the_overlay()
    {
        var game = TestGame.Require();
        var icon = new RgbaImage(48, 32, Enumerable.Repeat((byte)0xC0, 48 * 32 * 4).ToArray());
        var withIcon = Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon);

        var without = Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon: null);

        Assert.Equal(withIcon.FileCount - 2, without.FileCount);
        Assert.False(File.Exists(Overlay.File("menu/common.tpf.dcx")));
        Shadps4Installer.Uninstall(_overlay);
        Assert.False(Directory.Exists(_overlay));
    }

    [Fact]
    public void A_file_replaced_since_the_install_blocks_install_and_uninstall()
    {
        var game = TestGame.Require();
        Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon: null);
        File.WriteAllBytes(Overlay.File(GamePaths.CommonEvents), [1, 2, 3]);
        var files = Snapshot();

        Assert.Throws<ModException>(() => Shadps4Installer.Install(game, _overlay, ToolConfig.Default, icon: null));
        Assert.Throws<ModException>(() => Shadps4Installer.Uninstall(_overlay));
        Assert.Equal(files, Snapshot());
    }

    [Fact]
    public void Uninstall_refuses_an_overlay_without_this_tool()
    {
        Directory.CreateDirectory(_overlay);
        Assert.Throws<ModException>(() => Shadps4Installer.Uninstall(_overlay));

        Directory.CreateDirectory(Path.Combine(_overlay, Shadps4Installer.StateFolder));
        Assert.Throws<ModException>(() => Shadps4Installer.Uninstall(_overlay));
        Assert.False(Shadps4Installer.IsInstalled(_overlay));
    }

    private Dictionary<string, string> Snapshot() =>
        Directory.EnumerateFiles(_overlay, "*", SearchOption.AllDirectories)
            .Where(f => !f.EndsWith(ModManifest.FileName, StringComparison.Ordinal))
            .ToDictionary(f => f, f => ModManifest.Hash(File.ReadAllBytes(f)));
}
