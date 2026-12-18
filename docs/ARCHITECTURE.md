# Architecture

`WslZoxideCmdPal` is an out-of-process PowerToys Command Palette (CmdPal) extension targeting `net9.0-windows10.0.26100.0` with AOT/trim compatibility.

## Components

- **COM Host & Extension Entry (`Program.cs`, `WslZoxideCmdPal.cs`, `Package.appxmanifest`)**
  - `Program.Main` handles `-RegisterProcessAsComServer` and hosts `WslZoxideCmdPal` (`IExtension`) via `Shmuelie.WinRTServer.ComServer`.
  - `Package.appxmanifest` registers the COM `ExeServer` CLSID and `com.microsoft.commandpalette` `AppExtension`.

- **Command Provider & Settings (`WslZoxideCommandsProvider.cs`, `Pages/WslZoxideSettings.cs`)**
  - `WslZoxideCommandsProvider` instantiates `WslZoxideSettings` (`JsonSettingsManager` persisted to `%LOCALAPPDATA%\WslZoxideCmdPal\settings.json`) and exposes a shared `WslZoxidePage` alongside the top-level **WSL Zoxide: Refresh Cache** command.

- **List Page, Caching & Sync (`Pages/WslZoxidePage.cs`, `Pages/ZoxideJsonContext.cs`)**
  - **Cold start:** Loads `%LOCALAPPDATA%\WslZoxideCmdPal\cache.json` immediately on construction using `System.Text.Json` source generation (`ZoxideJsonContext`, zero runtime reflection).
  - **Background refresh:** Runs `wsl.exe` (`$WSL_DISTRO_NAME` and `zoxide query -l`) off the UI thread with `CancellationTokenSource` cancellation and a 3 s process wait timeout; writes updates atomically via `cache.json.tmp` + overwrite.
  - **Filtering & ranking:** Splits the query into space-separated terms, scores each term with `FuzzyMatcher.Score` against both `Name` (2x weight) and `Path`, and breaks ties using `zoxide` frecency order, capped by `MaxResults`.

- **Fuzzy Matcher (`Pages/FuzzyMatcher.cs`)**
  - Zero-allocation `ReadOnlySpan<char>` subsequence scorer rewarding exact matches, start-of-string, consecutive characters, and delimiter/camelCase boundaries.

- **Actions (`Pages/Commands.cs`)**
  - `OpenAlacrittyCommand`: Launches the configured terminal with `{distro}` and `{path}` substitutions and bumps `zoxide` frecency asynchronously (`wsl.exe ... -- zoxide add`).
  - `MoreCommands` on each item: **Open in VS Code (WSL)**, **Open in Windows Explorer** (`Ctrl+E`), **Copy Linux Path**, and **Refresh Zoxide Cache**.
