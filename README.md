# YMH219 Notepad Application

A local notes manager built with C#, .NET 10, and Windows Forms for the YMH219 Object-Oriented Programming course. The completed application will demonstrate classes, collections, file I/O, JSON serialization, validation, and error handling without a database or backend.

> Project status: feature complete. All mandatory assignment requirements plus search and automatic saving are implemented and covered by automated and manual verification.

## Student Information

- Student name: **TODO: add student name**
- Student number: **TODO: add student number**

## Planned Features

### Interface foundation

- [x] Responsive main window with notes sidebar and editor workspace.
- [x] Empty-state, metadata, note-count, and application-status presentation.
- [x] Accessible control names, keyboard tab order, and resizing support.

### Mandatory

- [x] Add a note with a title and content.
- [x] List all notes.
- [x] Edit a note.
- [x] Delete a note with confirmation.
- [x] Save notes to JSON after every successful change.
- [x] Load notes automatically at startup.
- [x] Export a selected note to UTF-8 TXT.
- [x] Handle missing, corrupt, and unwritable files.
- [x] Define a `Note` class with identity, text, and timestamps.
- [x] Manage notes in a `List<Note>` collection.

### Optional, after mandatory work

- [x] Search by title or content.
- [x] Save automatically after successful changes.
- [ ] Categories.
- [ ] Tags.
- [ ] Rich-text formatting.

## Technology

- C# and .NET 10
- Windows Forms
- `System.Text.Json` and `System.IO`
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

## Local Storage

Notes are serialized as readable JSON at:

```text
%LOCALAPPDATA%\YMH219\NotepadApp\notes.json
```

The repository writes a temporary file before replacing `notes.json`. A missing file is treated as a first run. If JSON is malformed, the application starts safely with an empty list, shows a warning, and preserves a timestamped `notes.corrupt-*.json` copy for recovery.

## Screenshots

### Notes and editor

![Notepad application with a selected note](docs/screenshots/main-window.png)

### Search by title or content

![Notepad application showing filtered search results](docs/screenshots/search-notes.png)

## Current Limitations

- Categories, tags, and rich-text formatting are optional and are not implemented.
- Student name and student number still need to be supplied before submission.
- Testing on a second physical computer and submission through Google Classroom remain manual student tasks.
