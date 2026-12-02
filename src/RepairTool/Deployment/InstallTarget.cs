namespace RepairTool.Deployment;

internal enum InstallTarget
{
    /// <summary>bbport (native PC port): <c>&lt;bbport&gt;\mods\RepairTool</c>, built on the layers of its last start.</summary>
    Bbport,

    /// <summary>shadPS4: the <c>&lt;game&gt;-mods</c> overlay, looked up before <c>-UPDATE</c> and the game.</summary>
    Shadps4,
}
