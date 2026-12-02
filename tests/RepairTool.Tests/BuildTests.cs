using Bloodborne.Tests;
using RepairTool.Deployment;
using RepairTool.Layering;

namespace RepairTool.Tests;

public sealed class BuildTests : IDisposable
{
    private readonly string _out = Directory.CreateTempSubdirectory("bb-repair-tool-build-").FullName;

    public void Dispose() => Directory.Delete(_out, recursive: true);

    [Fact]
    public void Build_writes_the_mod_folder_and_its_manifest_on_the_game_alone()
    {
        var game = TestGame.Require();

        var built = BbportInstaller.Build(game, _out, ToolConfig.Default, icon: null);

        Assert.Equal(Path.Combine(_out, BbportInstaller.FolderName), built.Folder);
        var manifest = ModManifest.TryLoad(built.Folder)!;
        Assert.Equal(built.FileCount, manifest.Files.Count);
        var folder = new Layer(BbportInstaller.FolderName, built.Folder);
        Assert.All(manifest.Files, file =>
        {
            Assert.Equal("game", file.BaseLayer);
            Assert.Equal(ModManifest.Hash(File.ReadAllBytes(new Layer("game", game.Root).File(file.GamePath))), file.BaseSha256);
            Assert.Equal(file.Sha256, ModManifest.Hash(File.ReadAllBytes(folder.File(file.GamePath))));
        });
        Assert.DoesNotContain(built.Folder, manifest.Serialize(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Build_replaces_its_own_folder_and_refuses_any_other()
    {
        var game = TestGame.Require();
        var first = BbportInstaller.Build(game, _out, ToolConfig.Default, icon: null);

        Assert.Equal(first.FileCount, BbportInstaller.Build(game, _out, new ToolConfig(4), icon: null).FileCount);

        File.Delete(Path.Combine(first.Folder, ModManifest.FileName));
        Assert.Throws<ModException>(() => BbportInstaller.Build(game, _out, ToolConfig.Default, icon: null));
    }
}
