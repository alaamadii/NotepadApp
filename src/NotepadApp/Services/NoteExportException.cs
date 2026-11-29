namespace NotepadApp.Services;

public sealed class NoteExportException : Exception
{
    public NoteExportException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
