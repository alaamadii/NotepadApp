using System.Globalization;
using System.Text;
using NotepadApp.Models;

namespace NotepadApp.Services;

public sealed class TextExportService
{
    public void Export(Note note, string filePath)
    {
        ArgumentNullException.ThrowIfNull(note);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("An export file path is required.", nameof(filePath));
        }

        try
        {
            using var writer = new StreamWriter(
                Path.GetFullPath(filePath),
                append: false,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            writer.WriteLine(note.Title);
            writer.WriteLine($"Created: {note.CreatedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)}");
            writer.WriteLine($"Edited: {note.UpdatedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)}");
            writer.WriteLine();
            writer.Write(note.Content);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new NoteExportException("The note could not be exported to the selected file.", exception);
        }
    }
}
