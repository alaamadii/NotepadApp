using System.Text;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Repositories;

public sealed class JsonNoteRepository : INoteRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
    };

    private readonly string _filePath;

    public JsonNoteRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("A storage file path is required.", nameof(filePath));
        }

        _filePath = Path.GetFullPath(filePath);
    }

    public string FilePath => _filePath;

    public IReadOnlyList<Note> Load()
    {
        if (!File.Exists(_filePath))
        {
            return Array.Empty<Note>();
        }

        try
        {
            string json = File.ReadAllText(_filePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
            {
                return Array.Empty<Note>();
            }

            List<Note> notes = JsonSerializer.Deserialize<List<Note>>(json, SerializerOptions) ?? [];
            Normalize(notes);
            return notes;
        }
        catch (JsonException exception)
        {
            string? recoveryPath = PreserveCorruptFile();
            throw new NoteStorageException(
                "The notes file is not valid JSON. The application will start with an empty list.",
                exception,
                recoveryPath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new NoteStorageException("The notes file could not be read.", exception);
        }
    }

    public void Save(IReadOnlyCollection<Note> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);

        string? directory = Path.GetDirectoryName(_filePath);
        string temporaryPath = _filePath + ".tmp";

        try
        {
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(notes, SerializerOptions);
            File.WriteAllText(temporaryPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            TryDeleteTemporaryFile(temporaryPath);
            throw new NoteStorageException("The notes file could not be saved.", exception);
        }
    }

    private static void Normalize(IEnumerable<Note> notes)
    {
        DateTime now = DateTime.Now;

        foreach (Note note in notes)
        {
            if (note.Id == Guid.Empty)
            {
                note.Id = Guid.NewGuid();
            }

            note.Title ??= string.Empty;
            note.Content ??= string.Empty;

            if (note.CreatedAt == default)
            {
                note.CreatedAt = now;
            }

            if (note.UpdatedAt == default || note.UpdatedAt < note.CreatedAt)
            {
                note.UpdatedAt = note.CreatedAt;
            }
        }
    }

    private string? PreserveCorruptFile()
    {
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            string fileName = Path.GetFileNameWithoutExtension(_filePath);
            string extension = Path.GetExtension(_filePath);
            string backupName = $"{fileName}.corrupt-{DateTime.Now:yyyyMMdd-HHmmssfff}{extension}";
            string backupPath = Path.Combine(directory ?? string.Empty, backupName);
            File.Copy(_filePath, backupPath, overwrite: false);
            return backupPath;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static void TryDeleteTemporaryFile(string temporaryPath)
    {
        try
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The original exception is more useful to the user than temporary-file cleanup failure.
        }
    }
}
