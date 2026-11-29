# Testing Strategy

## Goals

Tests protect the note model, validation rules, note operations, serialization, recovery from invalid files, and TXT export. UI layout will be checked manually because the core assignment does not require a UI automation framework.

## Automated Tests

The xUnit project is `tests/NotepadApp.Tests`. Tests currently verify the `Note` model defaults and the `MainForm` interface shell's safe empty state, action availability, and minimum-size layout.

Run all tests:

```powershell
dotnet test NotepadApp.sln --configuration Release
```

## Planned Test Areas

- `NoteValidator`: required title/content and boundary cases.
- `NoteService`: add, update, delete, list, and search behavior.
- `JsonNoteRepository`: round-trip serialization, missing file, malformed JSON, and file errors.
- `TextExportService`: expected text output and write failures.

## Manual Checks

- The application starts and closes normally.
- Controls resize and remain readable.
- Selecting a note shows the correct details.
- Confirmation and error messages are understandable.
- Notes remain after closing and reopening the application.
- A TXT export opens in a standard text editor.

Record real screenshot evidence only after the corresponding interface exists.
