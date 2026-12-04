using Bloodborne.Formats;
using static RepairTool.Patching.EventCode;

namespace RepairTool.Patching;

/// <summary>
/// The repair event in common.emevd, started from event 0 (which runs again at each map load): the tool's marker seen on
/// the player, the repair and the halo are given, then the event waits for the marker to end and starts over.
/// </summary>
internal static class CommonEvents
{
    /// <param name="emevd">common.emevd, decompressed.</param>
    /// <param name="scope">The weapons the repair given covers.</param>
    /// <exception cref="InvalidOperationException">The file already has the mod's event, or its event 0 can end early.</exception>
    public static byte[] Patch(ReadOnlySpan<byte> emevd, RepairScope scope)
    {
        var file = Emevd.Read(emevd);
        if (file.Find(ModIds.RepairEvent) is not null)
        {
            throw new InvalidOperationException($"common.emevd already has the event {ModIds.RepairEvent}: built from a file this tool made?");
        }

        var constructor = file.Find(0) ?? throw new InvalidOperationException("common.emevd has no event 0.");
        if (constructor.Instructions.Any(i => Ends.Contains((i.Bank, i.Id))))
        {
            throw new InvalidOperationException("common.emevd's event 0 can end before the line the mod appends.");
        }

        constructor.Instructions.Add(Start(0, ModIds.RepairEvent));
        file.Events.Add(new EmevdEvent(ModIds.RepairEvent, 0,
        [
            WaitPlayerEffect(ModIds.Marker, present: true),
            GiveEffect(ModIds.Repair(scope)),
            GiveEffect(ModIds.Halo),
            WaitPlayerEffect(ModIds.Marker, present: false),
            Restart,
        ]));
        return file.Write();
    }
}
