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

The current PR 00 application opens a basic empty `MainForm`. The complete interface and note behavior are planned for later stages.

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
