# Requirements

## Purpose

Build a local Windows Forms notes manager that demonstrates object-oriented programming, file I/O, collections, and serialization. Notes must remain available after the application is closed and reopened.

## Implementation Status

The responsive `MainForm`, CRUD workflow, input validation, JSON persistence, automatic loading and saving, search, TXT export, and expected file-error handling are implemented. Automated tests and an end-to-end UI verification exercise the completed workflow.

## Mandatory Requirements

| ID | Requirement | Acceptance criterion | Status |
| --- | --- | --- | --- |
| M1 | Add note | A user can create a note with a title and content. | Complete |
| M2 | List notes | The application displays every stored note. | Complete |
| M3 | Edit note | A user can change an existing note. | Complete |
| M4 | Delete note | A user can delete an existing note after confirmation. | Complete |
| M5 | Save | Notes are serialized to a local JSON file. | Complete |
| M6 | Load | Saved notes load automatically at application startup. | Complete |
| M7 | TXT export | A selected note can be exported as a `.txt` file. | Complete |
| M8 | Error handling | Missing, invalid, or unwritable files are handled without an unhandled crash. | Complete |
| M9 | Class and collection | A `Note` class and a collection of notes are used. | Complete |
| M10 | Creation date | Each note records when it was created. | Complete |
| M11 | Modification date | Each note records when it was last edited. | Complete |

## Optional Enhancements

Optional work starts only after all mandatory requirements pass verification.

- Search by title or content. **Implemented.**
- Automatic saving after a successful data change. **Implemented.**
- Categories.
- Tags.
- Rich-text formatting such as bold or italic.

## Constraints

- C# and .NET 10.
- Windows Forms desktop UI.
- `System.Text.Json` and `System.IO` for local persistence.
- No database, backend, API, authentication, or required internet connection.
- xUnit tests and a GitHub Actions build.
