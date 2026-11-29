# Development Guide

## Prerequisites

- Windows 10 or later.
- .NET 10 SDK.
- Visual Studio with the .NET desktop development workload, or Visual Studio Code with C# tooling.
- Git.

Check the SDK:

```powershell
dotnet --version
```

## Restore

```powershell
dotnet restore NotepadApp.sln
```

## Build

```powershell
dotnet build NotepadApp.sln --configuration Release
```

## Run

```powershell
dotnet run --project src/NotepadApp/NotepadApp.csproj
```

The application opens the complete `MainForm`, loads local notes, and connects all CRUD, search, persistence, and export actions.

## Application Data

Runtime note data is stored outside the repository at:

```text
%LOCALAPPDATA%\YMH219\NotepadApp\notes.json
```

Delete or move this file only when deliberately testing first-run or recovery behavior. Generated note data must not be committed.

## Test

```powershell
dotnet test NotepadApp.sln --configuration Release
```

## Adding a Feature

1. Confirm whether it is mandatory or optional in `REQUIREMENTS.md`.
2. Keep presentation code in `Forms` and non-visual logic in the appropriate service, repository, or validation folder.
3. Add tests for non-visual behavior.
4. Run the Release build and tests.
5. Update the feature checklist and relevant design documentation.
