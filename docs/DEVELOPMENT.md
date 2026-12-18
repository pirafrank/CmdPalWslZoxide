# Development Guide

## Prerequisites

- **Windows 10/11** with **Developer Mode** enabled (required for `Add-AppxPackage -Register`).
- **.NET 9 SDK** (`net9.0-windows10.0.26100.0`).
- **PowerToys** with Command Palette enabled.
- **WSL2** with `zoxide` installed and on `PATH` (plus `alacritty.exe` or another terminal on Windows `PATH`).

## Dev Loop

Command Palette hosts extensions out-of-process (`WslZoxideCmdPal.exe`), which locks the binary while running.

### VS Code Tasks (Recommended)

Defined in [`.vscode/tasks.json`](../.vscode/tasks.json):

- **Build & Register (`Ctrl+Shift+B` / `build-and-register`):** Builds `Debug | x64` and runs `Add-AppxPackage -ForceApplicationShutdown -Register` on the generated `AppxManifest.xml`, stopping any running extension instance automatically.
- **Unregister (`unregister-dev-package`):** Removes the registered dev `AppxPackage`.

### Manual CLI Loop

1. Stop the running COM server process (if active):
   ```powershell
   Stop-Process -Name WslZoxideCmdPal -Force -ErrorAction SilentlyContinue
   ```
2. Build (`Debug` or `Release`):
   ```powershell
   dotnet build -c Debug -p:Platform=x64
   # or for trimmed Release:
   dotnet build -c Release -p:Platform=x64
   ```
3. Register (required on first run or after manifest changes):
   ```powershell
   Add-AppxPackage -ForceApplicationShutdown -Register .\bin\x64\Debug\net9.0-windows10.0.26100.0\win-x64\AppxManifest.xml
   ```
4. Reload in Command Palette (`Win + Alt + Space`): run **Reload** from the palette root, or simply reopen **WSL Zoxide** so Command Palette spawns the updated binary.

## Debugging

Defined in [`.vscode/launch.json`](../.vscode/launch.json):

1. Trigger **WSL Zoxide** in Command Palette so `WslZoxideCmdPal.exe` is running.
2. Run **Attach to WslZoxideCmdPal** (`F5`) in VS Code to attach the `coreclr` debugger to `WslZoxideCmdPal.exe`.
