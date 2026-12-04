using System.Buffers.Binary;
using Bloodborne.Formats;
using Bloodborne.Tests;
using RepairTool.Imaging;
using RepairTool.Layering;
using RepairTool.Patching;

namespace RepairTool.Tests;

public class ModPatcherTests
{
    [Fact]
    public void The_mod_built_on_the_game_has_its_rows_event_and_texts()
    {
        var files = LayeredFiles.Game(TestGame.Require());

        var mod = ModPatcher.Build(files, new ToolConfig(5));

        Assert.Equal(ModPatcher.Targets(files, withIcon: false).Order(), mod.Keys.Order());
        var defs = ParamDefCatalog.Read(files.Read(GamePaths.ParamDefs));
        var gameParam = GameParamArchive.Read(mod[GamePaths.GameParam]);
        var tool = gameParam.Open("EquipParamGoods.param", defs).Find(ModIds.Tool)!;
        Assert.Equal((ModIds.Marker, 5L, 0L), (tool.GetInteger("refId"), tool.GetInteger("bulletConsumeNum"), tool.GetInteger("isEnhance")));
        Assert.Equal(ModIds.IconTemplate, tool.GetInteger("iconId"));
        Assert.Equal((0L, 0L), (tool.GetInteger("useLimitCategory"), tool.GetInteger("useLimitCategory2")));
        var effects = gameParam.Open("SpEffectParam.param", defs);
        var halo = effects.Find(ModIds.Halo)!;
        Assert.Equal((10000L, 0L), (halo.GetInteger("spCategory"), halo.GetInteger("magicAttackPower")));
        Assert.Equal(0L, effects.Find(ModIds.Marker)!.GetInteger("spCategory"));
        var repair = effects.Find(ModIds.HeldWeaponRepair)!;
        Assert.Equal((26L, 1L, -150L, 0L), (repair.GetInteger("stateInfo"), repair.GetInteger("wepParamChange"), repair.GetInteger("insideDurability"), repair.GetInteger("spCategory")));
        var shop = gameParam.Open("ShopLineupParam.param", defs);
        Assert.All(ModIds.ShopLineups, lineup =>
        {
            var line = shop.Find(lineup + ModIds.ShopRowOffset)!;
            Assert.Equal((ModIds.Tool, ToolParams.ShopPrice, -1L), (line.GetInteger("equipId"), line.GetInteger("value"), line.GetInteger("qwcId")));
        });

        Assert.Equal(ModIds.HeldWeaponRepair, GivenRepair(mod));
        Assert.True(Emevd.Read(Dcx.Decompress(mod[GamePaths.CommonEvents]).Body).Find(0)!.Instructions[^1].Is(2000, 0));

        Assert.Equal("Poudre de réparation", ReadText(mod[GamePaths.ItemTexts("frafr")], ItemTextIds.GoodsNames, ModIds.Tool));
        Assert.Equal("Repairs the weapon in hand. Consumes 5 Quicksilver Bullets.", ReadText(mod[GamePaths.ItemTexts("engus")], ItemTextIds.GoodsInfo, ModIds.Tool));
    }

    [Fact]
    public void The_both_weapons_variant_gives_the_game_s_repair_without_a_row_of_its_own()
    {
        var files = LayeredFiles.Game(TestGame.Require());

        var mod = ModPatcher.Build(files, ToolConfig.Default with { Repair = RepairScope.BothWeapons });

        var defs = ParamDefCatalog.Read(files.Read(GamePaths.ParamDefs));
        var effects = GameParamArchive.Read(mod[GamePaths.GameParam]).Open("SpEffectParam.param", defs);
        Assert.Null(effects.Find(ModIds.HeldWeaponRepair));
        Assert.NotNull(effects.Find(ModIds.Halo));
        Assert.Equal(ModIds.BothWeaponsRepair, GivenRepair(mod));
        Assert.StartsWith("Outil de chasseur qui répare les deux armes de main droite.", ReadText(mod[GamePaths.ItemTexts("frafr")], ItemTextIds.GoodsCaptions, ModIds.Tool), StringComparison.Ordinal);
        Assert.Equal("Repairs right-hand weapons. Consumes 6 Quicksilver Bullets.", ReadText(mod[GamePaths.ItemTexts("engus")], ItemTextIds.GoodsInfo, ModIds.Tool));
    }

    /// <summary>The effect the repair event gives (2004:8, player, effect).</summary>
    private static int GivenRepair(IReadOnlyDictionary<string, byte[]> mod) =>
        Emevd.Read(Dcx.Decompress(mod[GamePaths.CommonEvents]).Body).Find(ModIds.RepairEvent)!.Instructions
            .Where(i => i.Is(2004, 8))
            .Select(i => BinaryPrimitives.ReadInt32LittleEndian(i.Arguments.Span[4..]))
            .First(effect => effect != ModIds.Halo);

    [Fact]
    public void An_icon_image_becomes_the_tool_s_picture_and_its_small_icon()
    {
        var files = LayeredFiles.Game(TestGame.Require());
        var pixels = new byte[48 * 32 * 4];
        for (var i = 0; i < 48 * 32; i++)
        {
            (pixels[i * 4], pixels[(i * 4) + 1], pixels[(i * 4) + 2], pixels[(i * 4) + 3]) = (200, 150, 20, 255);
        }

        var mod = ModPatcher.Build(files, ToolConfig.Default, new RgbaImage(48, 32, pixels));

        Assert.Equal(ModPatcher.Targets(files, withIcon: true).Order(), mod.Keys.Order());
        var defs = ParamDefCatalog.Read(files.Read(GamePaths.ParamDefs));
        Assert.Equal(ModIds.Icon, GameParamArchive.Read(mod[GamePaths.GameParam]).Open("EquipParamGoods.param", defs).Find(ModIds.Tool)!.GetInteger("iconId"));
        var texture = Tpf.Read(Dcx.Decompress(mod[ToolIcon.PicturePath(ModIds.Icon)]).Body).Textures.Single();
        Assert.Equal(("MENU_Knowledge_00184", (short)400, (short)400), (texture.Name, texture.Width, texture.Height));
        var decoded = Bc7.Decode(Ps4Tiling.Untile2D(texture.Data, 100, 100, Bc7.BlockSize), 400, 400);
        var centre = (((200 * 400) + 200) * 4);
        Assert.InRange(decoded[centre], 198, 202);
        Assert.Equal(255, decoded[centre + 3]);
        Assert.Equal(0, decoded[3]);

        // Icon 184: cell 40 of MENU_Icon_00002 (row 3, column 4), pixels 320-399 × 240-319, blocks 80-99 × 60-79.
        var before = Tpf.Read(Dcx.Decompress(files.Read(ToolIcon.AtlasPath)).Body).Textures;
        var after = Tpf.Read(Dcx.Decompress(mod[ToolIcon.AtlasPath]).Body).Textures;
        Assert.Equal(before.Select(t => t.Name), after.Select(t => t.Name));
        Assert.All(after.Where(t => t.Name != "MENU_Icon_00002"), t => Assert.Equal(before.Single(b => b.Name == t.Name).Data, t.Data));
        var (oldBlocks, newBlocks) = (Untiled(before), Untiled(after));
        var cell = new byte[20 * 20 * Bc7.BlockSize];
        for (var by = 0; by < 256; by++)
        {
            for (var bx = 0; bx < 256; bx++)
            {
                var block = ((by * 256) + bx) * Bc7.BlockSize;
                if (bx is >= 80 and < 100 && by is >= 60 and < 80)
                {
                    newBlocks.AsSpan(block, Bc7.BlockSize).CopyTo(cell.AsSpan((((by - 60) * 20) + bx - 80) * Bc7.BlockSize));
                }
                else
                {
                    Assert.True(oldBlocks.AsSpan(block, Bc7.BlockSize).SequenceEqual(newBlocks.AsSpan(block, Bc7.BlockSize)), $"block {bx},{by}");
                }
            }
        }

        var small = Bc7.Decode(cell, 80, 80);
        Assert.InRange(small[((40 * 80) + 40) * 4], 198, 202);
        Assert.Equal(255, small[(((40 * 80) + 40) * 4) + 3]);
        Assert.Equal(0, small[3]);
    }

    private static byte[] Untiled(IReadOnlyList<TpfTexture> textures) =>
        Ps4Tiling.Untile2D(textures.Single(t => t.Name == "MENU_Icon_00002").Data, 256, 256, Bc7.BlockSize);

    [Fact]
    public void The_mod_refuses_to_build_on_its_own_files()
    {
        var game = TestGame.Require();
        var mod = ModPatcher.Build(LayeredFiles.Game(game), ToolConfig.Default);
        var built = Path.Combine(Path.GetTempPath(), "bb-repair-tool-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var (path, data) in mod)
            {
                var file = new Layer("mod", built).File(path);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllBytes(file, data);
            }

            var stacked = new LayeredFiles([.. LayeredFiles.Game(game).Layers, new Layer("mod", built)]);

            Assert.Throws<InvalidOperationException>(() => ModPatcher.Build(stacked, ToolConfig.Default));
        }
        finally
        {
            Directory.Delete(built, recursive: true);
        }
    }

    private static string ReadText(byte[] msgbndDcx, int fmgId, int textId)
    {
        var archive = Bnd4Archive.Read(Dcx.Decompress(msgbndDcx).Body);
        return Fmg.Read(archive.Open(archive.FindById(fmgId)).Span)[textId];
    }
}
