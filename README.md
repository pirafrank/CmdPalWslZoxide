# ⚡ cmdpal-wsl-zoxide

A fast PowerToys Command Palette (CmdPal) extension for searching your WSL2 `zoxide` directories and opening them directly in Alacritty (or any configured terminal).

It keeps keystroke latency under 1 ms by caching your `zoxide` list in memory and on disk (`%LOCALAPPDATA%\WslZoxideCmdPal\cache.json`), refreshing asynchronously from WSL2 in the background, and filtering with an AOT-safe fuzzy matcher.

![WSL Zoxide Demo](.assets/demo.gif)

## Features

- **Instant fuzzy search:** Boundary-aware subsequence matching ranked with `zoxide` frecency tie-breaking.
- **Persistent cache:** Directories are searchable immediately after a cold boot before WSL2 starts.
- **Context actions (`MoreCommands`):**
  - Open in VS Code (`vscode-remote://wsl+...`)
  - Open in Windows Explorer (`\\wsl.localhost\...`)
  - Copy Linux path
  - Refresh cache
- **Top-level refresh command:** Force-sync directories from WSL2 without opening the list.
- **Configurable terminal & distro:** Swap terminals, arguments, max results, or override the default WSL2 distro from CmdPal Settings.
- **AOT-ready:** Uses `System.Text.Json` source generation with no runtime reflection.

## Requirements

- Windows 10/11 with **PowerToys Command Palette**
- **WSL2** with `zoxide` installed and available in your shell
- **Alacritty** (default) or another terminal executable accessible on Windows `PATH` (or configured via full path in settings)

## Installation

### From Releases
1. Download the latest `.msix` from the [Releases](../../releases) page.
2. Open the package to install it (or install via PowerShell: `Add-AppxPackage .\cmdpal-wsl-zoxide-vX.Y.Z-x64.msix`).
3. Open PowerToys Command Palette (`Win + Alt + Space`) and search for **WSL Zoxide**.

## Usage

- **Search & open:** Run **WSL Zoxide (Alacritty)**, type space-separated or fuzzy terms, and press `Enter` to open the directory.
- **Secondary actions:** Highlight a result and open the context menu (`Ctrl + K` or `...`) for VS Code, Windows Explorer, Copy Linux Path, or Refresh Cache.
- **Force refresh:** Run **WSL Zoxide: Refresh Cache** directly from the Command Palette root.

## Settings

Configure under **Command Palette → Settings → Extensions → WSL Zoxide**:

| Setting | Default | Description |
| :--- | :--- | :--- |
| **Terminal executable** | `alacritty.exe` | Executable name on `PATH` or full path |
| **Terminal arguments** | `-e wsl.exe -d {distro} --cd "{path}"` | Supports `{path}` and `{distro}` placeholders |
| **WSL distro override** | *(empty)* | Leave blank to use the default WSL2 distro |
| **Max results** | `25` | Maximum matching directories shown (`1`–`100`) |

### Terminal Presets

- **Alacritty:** `alacritty.exe` / `-e wsl.exe -d {distro} --cd "{path}"`
- **Windows Terminal:** `wt.exe` / `new-tab wsl.exe -d {distro} --cd "{path}"`
- **WezTerm:** `wezterm-gui.exe` / `start -- wsl.exe -d {distro} --cd "{path}"`

## Build from Source

### Prerequisites
- .NET 8 or 9 SDK
- Windows App SDK workload (or Visual Studio with Windows App Development workloads)

### Build
```powershell
git clone https://github.com/pirafrank/cmdpal-wsl-zoxide.git
cd cmdpal-wsl-zoxide
dotnet build -c Release -p:Platform=x64
```

## Documentation

- [Development Guide](docs/DEVELOPMENT.md) — dev loop, VS Code tasks/debugging, and reloading in Command Palette.
- [Architecture](docs/ARCHITECTURE.md) — COM hosting, caching/sync pipeline, fuzzy matching, and commands.

## License

Licensed under the [MIT License](LICENSE).
