using NotepadApp.Forms;
using NotepadApp.Repositories;
using NotepadApp.Services;
using NotepadApp.Validation;

namespace NotepadApp;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        string dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219",
            "NotepadApp");
        string notesFilePath = Path.Combine(dataDirectory, "notes.json");

        var repository = new JsonNoteRepository(notesFilePath);
        var noteService = new NoteService(repository, new NoteValidator());
        var exportService = new TextExportService();

        Application.Run(new MainForm(noteService, exportService));
    }
}
