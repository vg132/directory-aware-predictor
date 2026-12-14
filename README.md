# Directory Aware Predictor

A PowerShell 7 **PSReadLine command predictor** that ranks history by working directory:

- **Directory-bound commands** (navigation: `cd`, `Set-Location`, `pushd`, …) only appear when they were recorded in the **current folder**.
- **All other commands** are treated as **global** and can appear in any folder (for example `dotnet build`, `code .`, `git pull`).

Recording and filtering use **regex patterns** you configure from `$PROFILE`, similar to `Set-PSReadLineOption -AddToHistoryHandler`.

## Requirements

- [PowerShell 7.6+](https://github.com/PowerShell/PowerShell) (`pwsh`) — matches `Microsoft.PowerShell.SDK` **7.6.11** used to build this module
- [.NET SDK 10+](https://dotnet.microsoft.com/download) to build from source
- PSReadLine (included with PowerShell 7)
- **Not** compatible with Windows PowerShell 5.1

## Development build

```powershell
git clone <your-repo-url>
cd directory-aware-predictor
dotnet build
```

For local testing without installing to the module path:

```powershell
Import-Module .\bin\Debug\net10.0\DirectoryAwarePredictor.psd1
```

## Package for distribution

The project is configured to ship **only** `DirectoryAwarePredictor.dll` and `DirectoryAwarePredictor.psd1` (no PowerShell SDK payload).

```powershell
.\scripts\Package-Module.ps1 -Version 0.1.0
```

Outputs:

| Artifact | Path |
|----------|------|
| Module folder | `dist\DirectoryAwarePredictor\0.1.0\` |
| Zip archive | `dist\DirectoryAwarePredictor-0.1.0.zip` |

Copy the zip or folder to other machines (release asset, share, dotfiles repo, etc.).

## Install on another machine

1. Extract `DirectoryAwarePredictor-0.1.0.zip`.
2. Copy the version folder into a path on `$env:PSModulePath` (per-user path is usually first):

```powershell
$moduleRoot = Join-Path ($env:PSModulePath -split ';' | Select-Object -First 1) 'DirectoryAwarePredictor'
$dest = Join-Path $moduleRoot '0.1.0'
New-Item -ItemType Directory -Force -Path $dest
Copy-Item .\DirectoryAwarePredictor\0.1.0\* $dest
```

3. Verify:

```powershell
Get-Module DirectoryAwarePredictor -ListAvailable
Import-Module DirectoryAwarePredictor
Get-Command Set-DirectoryAwarePredictorOption
```

## Configuration (`$PROFILE`)

Define one regex for lines you **do not** want stored (same idea as `-AddToHistoryHandler` returning `$false`), and a separate pattern for **directory-bound** navigation commands.

```powershell
$filteredCommands = "^cd|^clear|^c|^cx|^slön|^code .$PROFILE|^cls|^exit|^notepad|^dir|^mkdir|^del|^iisreset|^ls|^move|exut|clear|clks|clea|clös|clar|cla|clss|claer|cks|c:|d:|e:|celar|cexit|cearl|cl|cs|dior|^copy"

Set-PSReadLineOption -PredictionSource HistoryAndPlugin   # or Plugin only
Set-PSReadLineOption -PredictionViewStyle ListView

Set-PSReadLineOption -AddToHistoryHandler {
    param([string]$line)
    return ($line -notmatch $filteredCommands)
}

Import-Module DirectoryAwarePredictor

Set-DirectoryAwarePredictorOption `
    -DirectoryBoundPattern '^(cd|chdir|set-location|sl|pushd|popd)\b' `
    -ExcludeFromHistoryPattern $filteredCommands
```

### Options

`Set-DirectoryAwarePredictorOption` returns the active settings:

| Parameter | Purpose |
|-----------|---------|
| `-DirectoryBoundPattern` | Regex; matching commands are scoped to the directory where they were run. |
| `-ExcludeFromHistoryPattern` | Regex; matching commands are **not** stored in the predictor history. |

**Defaults** (if you do not call the cmdlet):

- **Directory-bound:** `^(cd|chdir|set-location|sl|pushd|popd)\b`
- **Exclude from history:** none (everything successful is stored until you set a pattern)

**Tips**

- Keep **directory-bound** narrow (navigation only).
- Put noise and typos (`clear`, `cls`, `dir`, …) only in `$filteredCommands` / `-ExcludeFromHistoryPattern`.
- Use the **same** `$filteredCommands` for both `-AddToHistoryHandler` and `-ExcludeFromHistoryPattern` so PSReadLine and this module stay in sync.

## Updating

1. Bump `ModuleVersion` in `DirectoryAwarePredictor.psd1`.
2. Run `.\scripts\Package-Module.ps1 -Version <new-version>`.
3. Replace or add `DirectoryAwarePredictor\<version>\` under the user module path.

Reload after updating the DLL:

```powershell
Remove-Module DirectoryAwarePredictor -Force -ErrorAction SilentlyContinue
Import-Module DirectoryAwarePredictor
```

Or open a new `pwsh` session.

## Verify it works

```powershell
Get-Module DirectoryAwarePredictor | Format-List Name, Version, Path
Set-DirectoryAwarePredictorOption | Format-List
```

In a project folder, run a few commands, change directory, then use ListView (or type a prefix). Navigation history should stay local; other commands should still appear from other directories (tooltips show the recorded path).

## How it works

- Implements [`ICommandPredictor`](https://learn.microsoft.com/powershell/scripting/dev-cross-plat/create-cmdline-predictor) and registers via `IModuleAssemblyInitializer` when the module DLL loads.
- `OnCommandLineExecuted` records successful commands with the current directory.
- `GetSuggestion` returns ranked matches for inline prediction and ListView (up to 50 entries per request).
- History is **in-memory** for the session (not persisted to disk).

## License

Add your license here if you publish the repo.