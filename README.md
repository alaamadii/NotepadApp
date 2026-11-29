# YMH219 Notepad Application

A local notes manager built with C#, .NET 10, and Windows Forms for the YMH219 Object-Oriented Programming course. The completed application will demonstrate classes, collections, file I/O, JSON serialization, validation, and error handling without a database or backend.

> Project status: PR 01 interface shell. The solution now includes a responsive notes sidebar, editor workspace, action controls, initial empty state, documentation, tests, and CI. Note management and persistence are not implemented yet.

## Student Information

- Student name: **TODO: add student name**
- Student number: **TODO: add student number**

## Planned Features

### Interface foundation

- [x] Responsive main window with notes sidebar and editor workspace.
- [x] Empty-state, metadata, note-count, and application-status presentation.
- [x] Accessible control names, keyboard tab order, and resizing support.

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
|-- docs/                        Architecture, decisions, requirements, development, and testing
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

Project documentation:

- [Development guide](docs/DEVELOPMENT.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Design decisions](docs/DECISIONS.md)
- [Requirements](docs/REQUIREMENTS.md)
- [Testing strategy](docs/TESTING.md)

## Planned Local Storage

Notes will be serialized to a local `notes.json` file using `System.Text.Json`. A missing file will be treated as a first run with no notes. Corrupt data and save failures will be reported without crashing or silently destroying the original file.

## Screenshots

Real screenshots will be added after the user interface is implemented and manually verified.

- TODO: main note list and editor screenshot.
- TODO: create/edit note workflow screenshot.

## Current Limitations

- The PR 01 interface is present, but its action controls are intentionally not connected to business logic yet.
- CRUD, validation, JSON persistence, TXT export, search, and autosave are not implemented.
- Student information and real screenshots still need to be supplied before submission.
