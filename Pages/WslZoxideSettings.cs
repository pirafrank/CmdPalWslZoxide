using System;
using System.IO;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WslZoxideCmdPal.Pages;

internal sealed class WslZoxideSettings : JsonSettingsManager
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WslZoxideCmdPal",
        "settings.json");

    private readonly TextSetting _terminalExecutable = new(
        "terminalExecutable",
        "Terminal executable",
        "Executable name (on PATH) or full path to your terminal, e.g. alacritty.exe or wt.exe.",
        "alacritty.exe");

    private readonly TextSetting _terminalArgs = new(
        "terminalArgs",
        "Terminal arguments",
        "Supports {path} (Linux path) and {distro} placeholders.",
        "-e wsl.exe -d {distro} --cd \"{path}\"");

    private readonly TextSetting _wslDistroOverride = new(
        "wslDistroOverride",
        "WSL distro override (optional)",
        "Leave blank to use your default WSL2 distro (e.g. Ubuntu-24.04).",
        string.Empty);

    private readonly TextSetting _maxResults = new(
        "maxResults",
        "Max results",
        "Maximum number of matching directories shown in the list (1–100).",
        "25");

    public string TerminalExecutable =>
        string.IsNullOrWhiteSpace(_terminalExecutable.Value) ? "alacritty.exe" : _terminalExecutable.Value.Trim();

    public string TerminalArgs =>
        string.IsNullOrWhiteSpace(_terminalArgs.Value) ? "-e wsl.exe --cd \"{path}\"" : _terminalArgs.Value;

    public string WslDistroOverride => _wslDistroOverride.Value?.Trim() ?? string.Empty;

    public int MaxResults =>
        int.TryParse(_maxResults.Value, out var parsed)
            ? Math.Clamp(parsed, 1, 100)
            : 25;

    public WslZoxideSettings()
    {
        FilePath = SettingsPath;

        Settings.Add(_terminalExecutable);
        Settings.Add(_terminalArgs);
        Settings.Add(_wslDistroOverride);
        Settings.Add(_maxResults);

        LoadSettings();

        Settings.SettingsChanged += (_, _) => SaveSettings();
    }
}
