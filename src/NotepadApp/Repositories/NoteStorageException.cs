namespace NotepadApp.Repositories;

public sealed class NoteStorageException : Exception
{
    public NoteStorageException(string message, Exception innerException, string? recoveryPath = null)
        : base(message, innerException)
    {
        RecoveryPath = recoveryPath;
    }

    public string? RecoveryPath { get; }
}
