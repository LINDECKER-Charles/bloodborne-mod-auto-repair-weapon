namespace RepairTool;

/// <summary>A failure the user can act on: its message is shown as it is.</summary>
internal sealed class ModException : Exception
{
    public ModException()
    {
    }

    public ModException(string message)
        : base(message)
    {
    }

    public ModException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
