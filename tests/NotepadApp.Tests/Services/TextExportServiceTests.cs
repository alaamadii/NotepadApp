using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp.Tests.Services;

public sealed class TextExportServiceTests
{
    [Fact]
    public void Export_WritesMetadataAndContentAsUtf8Text()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"NotepadExportTests-{Guid.NewGuid():N}");
        string path = Path.Combine(directory, "note.txt");
        Directory.CreateDirectory(directory);

        try
        {
            var note = new Note
            {
                Title = "Study Notes",
                Content = "Review serialization.",
                CreatedAt = new DateTime(2026, 11, 29, 11, 0, 0),
                UpdatedAt = new DateTime(2026, 11, 29, 11, 15, 0),
            };

            new TextExportService().Export(note, path);
            string exported = File.ReadAllText(path);

            Assert.Contains(note.Title, exported, StringComparison.Ordinal);
            Assert.Contains("Created: 29/11/2026 11:00", exported, StringComparison.Ordinal);
            Assert.Contains("Edited: 29/11/2026 11:15", exported, StringComparison.Ordinal);
            Assert.EndsWith(note.Content, exported, StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
