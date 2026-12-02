using Bloodborne.Formats;

namespace RepairTool.Patching;

/// <summary>Adds texts to the FMGs of a message archive (item.msgbnd, menu.msgbnd), whose file IDs are the FMG IDs.</summary>
internal static class MessageTexts
{
    /// <param name="msgbndDcx">The archive of the base layer.</param>
    /// <param name="added">Per FMG ID, the texts to add.</param>
    /// <exception cref="InvalidOperationException">An added text ID is already used.</exception>
    public static byte[] Patch(ReadOnlySpan<byte> msgbndDcx, IReadOnlyDictionary<int, IReadOnlyDictionary<int, string>> added)
    {
        ArgumentNullException.ThrowIfNull(added);
        var dcx = Dcx.Decompress(msgbndDcx);
        var archive = Bnd4Archive.Read(dcx.Body);
        var replaced = new Dictionary<int, byte[]>();
        foreach (var (fmgId, texts) in added)
        {
            var entry = archive.FindById(fmgId);
            var fmg = archive.Open(entry).Span;
            var current = Fmg.Read(fmg);
            var taken = texts.Keys.Where(current.ContainsKey).ToList();
            if (taken.Count > 0)
            {
                throw new InvalidOperationException($"{entry.Name}: text IDs {string.Join(", ", taken)} are already used.");
            }

            replaced[fmgId] = Fmg.Write(fmg, current.Concat(texts).ToDictionary());
        }

        return Dcx.Compress(dcx.Header, archive.Rebuild(replaced));
    }
}
