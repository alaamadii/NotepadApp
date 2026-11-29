# YMH219 Notepad Application

A local notes manager built with C#, .NET 10, and Windows Forms for the YMH219 Object-Oriented Programming course. The completed application will demonstrate classes, collections, file I/O, JSON serialization, validation, and error handling without a database or backend.

> Project status: PR 00 foundation. The solution, base model, storage contract, documentation, test project, and CI configuration exist. Note management and persistence are not implemented yet.

## Student Information

- Student name: **TODO: add student name**
- Student number: **TODO: add student number**

## Planned Features

### Mandatory

- [ ] Add a note with a title and content.
- [ ] List all notes.
- [ ] Edit a note.
- [ ] Delete a note.
- [ ] Save notes to JSON.
- [ ] Load notes automatically at startup.
- [ ] Export a selected note to TXT.
- [ ] Handle missing, corrupt, and unwritable files.
- [x] Define a `Note` class with identity, text, and timestamps.
- [ ] Manage notes in a collection.

### Optional, after mandatory work

- [ ] Search by title or content.
- [ ] Save automatically after successful changes.
- [ ] Categories.
- [ ] Tags.
- [ ] Rich-text formatting.

## Technology

- C# and .NET 10
- Windows Forms
- `System.Text.Json` and `System.IO` (planned persistence)
- xUnit
- GitHub Actions

## Project Structure

```text
.
|-- src/NotepadApp/              Windows Forms application
|   |-- Forms/                   Presentation layer
|   |-- Models/                  Note data model
|   |-- Repositories/            Storage boundary and implementation
|   |-- Services/                Note operations and export
|   `-- Validation/              Input rules
|-- tests/NotepadApp.Tests/      xUnit tests
|-- .github/workflows/ci.yml     Windows build and test workflow
`-- NotepadApp.sln               Visual Studio solution
```

## Build and Run

Requirements: Windows and the .NET 10 SDK.

```powershell
dotnet restore NotepadApp.sln
dotnet build NotepadApp.sln --configuration Release
dotnet test NotepadApp.sln --configuration Release
dotnet run --project src/NotepadApp/NotepadApp.csproj
```

More detail is available in [DEVELOPMENT.md](DEVELOPMENT.md), [ARCHITECTURE.md](ARCHITECTURE.md), and [TESTING.md](TESTING.md).

## Planned Local Storage

Notes will be serialized to a local `notes.json` file using `System.Text.Json`. A missing file will be treated as a first run with no notes. Corrupt data and save failures will be reported without crashing or silently destroying the original file.

## Screenshots

Real screenshots will be added after the user interface is implemented and manually verified.

- TODO: main note list and editor screenshot.
- TODO: create/edit note workflow screenshot.

## Current Limitations

- The PR 00 form is intentionally empty.
- CRUD, validation, JSON persistence, TXT export, search, and autosave are not implemented.
- Student information and real screenshots still need to be supplied before submission.
