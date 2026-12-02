using System.Buffers.Binary;
using Bloodborne.Formats;

namespace RepairTool.Patching;

/// <summary>The event instructions the mod uses, encoded as the diagnostics proved them in game (common.emedf numbering).</summary>
internal static class EventCode
{
    private const int Player = 10000;

    /// <summary>Instructions that can end an event: none may run in event 0 before the line the mod appends.</summary>
    public static readonly IReadOnlySet<(int Bank, int Id)> Ends = new HashSet<(int, int)>
    {
        (1000, 2), (1000, 4), (1000, 6), (1000, 8), (1003, 2), (1003, 4), (1003, 6), (1003, 8), (1003, 10), (1003, 13),
        (1003, 16), (1005, 2),
    };

    public static EmevdInstruction Restart { get; } = new(1000, 4, Bytes(1, 0, 0, 0));

    /// <summary>2000:0 — starts <paramref name="eventId"/> in <paramref name="slot"/>, without arguments.</summary>
    public static EmevdInstruction Start(int slot, long eventId) => new(2000, 0, Ints(slot, checked((int)eventId), 0));

    /// <summary>4:5 on the main group: waits until the player has (or no longer has) the effect.</summary>
    public static EmevdInstruction WaitPlayerEffect(int spEffect, bool present) =>
        new(4, 5, (byte[])[.. Bytes(0, 0, 0, 0), .. Ints(Player, spEffect), .. Bytes(present ? 1 : 0, 0, 0, 0)]);

    /// <summary>2004:8 — gives the player an effect.</summary>
    public static EmevdInstruction GiveEffect(int spEffect) => new(2004, 8, Ints(Player, spEffect, 0));

    private static byte[] Bytes(params int[] values) => [.. values.Select(v => checked((byte)v))];

    private static byte[] Ints(params int[] values)
    {
        var bytes = new byte[values.Length * 4];
        for (var i = 0; i < values.Length; i++)
        {
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(i * 4), values[i]);
        }

        return bytes;
    }
}
