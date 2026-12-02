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
