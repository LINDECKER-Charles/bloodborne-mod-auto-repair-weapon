namespace RepairTool.Tests;

public sealed class ToolConfigTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("bb-repair-tool-config-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void A_cost_from_4_to_6_is_read(int bullets) =>
        Assert.Equal(bullets, ToolConfig.Load(Write($"{{ \"bulletCost\": {bullets} }}")).BulletCost);

    [Theory]
    [InlineData("3")]
    [InlineData("7")]
    [InlineData("5.5")]
    [InlineData("\"5\"")]
    [InlineData("null")]
    public void Any_other_cost_is_refused(string value) =>
        Assert.Throws<ModException>(() => ToolConfig.Load(Write($"{{ \"bulletCost\": {value} }}")));

    [Fact]
    public void The_icon_path_is_relative_to_the_file_and_null_keeps_the_vanilla_icon()
    {
        Assert.Equal(Path.Combine(_folder, "icons", "a.png"), ToolConfig.Load(Write("{ \"icon\": \"icons/a.png\" }")).IconPath);
        Assert.Null(ToolConfig.Load(Write("{ \"icon\": null }")).IconPath);
        Assert.Throws<ModException>(() => ToolConfig.Load(Write("{ \"icon\": 3 }")));
    }

    [Fact]
    public void The_repair_is_the_held_weapon_s_unless_both_is_asked()
    {
        Assert.Equal(RepairScope.HeldWeapon, ToolConfig.Load(Write("{}")).Repair);
        Assert.Equal(RepairScope.HeldWeapon, ToolConfig.Load(Write("{ \"repair\": \"held\" }")).Repair);
        Assert.Equal(RepairScope.BothWeapons, ToolConfig.Load(Write("{ \"repair\": \"both\" }")).Repair);
    }

    [Theory]
    [InlineData("\"Both\"")]
    [InlineData("\"all\"")]
    [InlineData("true")]
    [InlineData("null")]
    public void Any_other_repair_is_refused(string value) =>
        Assert.Throws<ModException>(() => ToolConfig.Load(Write($"{{ \"repair\": {value} }}")));

    [Fact]
    public void Invalid_json_is_refused() => Assert.Throws<ModException>(() => ToolConfig.Load(Write("{ bulletCost: 5 ")));

    [Fact]
    public void A_missing_file_or_key_means_the_default_of_6() =>
        Assert.Equal((6, 6), (ToolConfig.Load(Path.Combine(_folder, "absent.json")).BulletCost, ToolConfig.Load(Write("{}")).BulletCost));

    [Fact]
    public void The_shipped_file_is_valid_with_its_comments()
    {
        Assert.True(File.Exists(ToolConfig.DefaultPath));
        var shipped = ToolConfig.Load(ToolConfig.DefaultPath);
        Assert.Equal((6, RepairScope.HeldWeapon), (shipped.BulletCost, shipped.Repair));
        Assert.Equal(Path.Combine(Path.GetDirectoryName(ToolConfig.DefaultPath)!, "repair-powder.png"), shipped.IconPath);
        Assert.True(File.Exists(shipped.IconPath), "the icon the shipped settings name is shipped beside them");
    }

    private string Write(string json)
    {
        var path = Path.Combine(_folder, Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, json);
        return path;
    }
}
