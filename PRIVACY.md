# Privacy Policy

**WSL Zoxide** (also published as **WSL Zoxide for Command Palette**) respects your privacy.

## Data Collection

This extension does **not** collect, transmit, store remotely, or share any personal information, usage analytics, or telemetry. There are no ads, accounts, or external servers involved.

## Local Data Storage

To provide fast search results, the extension stores your WSL2 `zoxide` directory list locally on your device at:

```text
%LOCALAPPDATA%\WslZoxideCmdPal\cache.json
```

Extension settings (terminal executable, arguments, distro override, and max results) are managed locally by PowerToys Command Palette. You can delete the cache file or uninstall the extension at any time to remove this data.

## Local Execution

The extension runs strictly on your local machine to:

- Query your configured WSL2 distribution via `wsl.exe` and `zoxide`
- Launch your configured terminal, VS Code, or Windows Explorer at the selected directory
- Copy a selected directory path to your clipboard when explicitly requested

No data leaves your computer.

## Changes & Contact

If this policy is ever updated, the changes will be published in this repository. For questions, open an issue at [github.com/pirafrank/CmdPalWslZoxide/issues](https://github.com/pirafrank/CmdPalWslZoxide/issues).

*Last updated: December 20, 2026*
