using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WslZoxideCmdPal.Pages;

internal sealed partial class OpenAlacrittyCommand(
    WslZoxideSettings settings,
    string distro,
    string linuxPath) : InvokableCommand
{
    public override string Name => "Open in Terminal";

    public override CommandResult Invoke()
    {
        var effectiveDistro = string.IsNullOrEmpty(settings.WslDistroOverride)
            ? distro
            : settings.WslDistroOverride;

        var args = settings.TerminalArgs
            .Replace("{path}", linuxPath, StringComparison.OrdinalIgnoreCase)
            .Replace("{distro}", effectiveDistro, StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(effectiveDistro))
        {
            args = args.Replace("-d  ", string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = settings.TerminalExecutable,
            Arguments = args,
            UseShellExecute = false,
            CreateNoWindow = true,
        });

        BumpZoxideScoreAsync(effectiveDistro, linuxPath);
        return CommandResult.Dismiss();
    }

    internal static void BumpZoxideScoreAsync(string distro, string path)
    {
        _ = Task.Run(() =>
        {
            try
            {
                var wslArgs = string.IsNullOrEmpty(distro)
                    ? $"-- zoxide add \"{path}\""
                    : $"-d \"{distro}\" -- zoxide add \"{path}\"";

                using var p = Process.Start(new ProcessStartInfo
                {
                    FileName = "wsl.exe",
                    Arguments = wslArgs,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                });
            }
            catch { }
        });
    }
}

internal sealed partial class OpenVsCodeCommand(string distro, string linuxPath) : InvokableCommand
{
    public override string Name => "Open in VS Code (WSL)";

    public override CommandResult Invoke()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c code --folder-uri \"vscode-remote://wsl+{distro}{linuxPath}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
        });

        OpenAlacrittyCommand.BumpZoxideScoreAsync(distro, linuxPath);
        return CommandResult.Dismiss();
    }
}

internal sealed partial class OpenExplorerCommand(string distro, string linuxPath) : InvokableCommand
{
    public override string Name => "Open in Windows Explorer";

    public override CommandResult Invoke()
    {
        var uncPath = $@"\\wsl.localhost\{distro}{linuxPath.Replace('/', '\\')}";
        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = $"\"{uncPath}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
        });

        return CommandResult.Dismiss();
    }
}

internal sealed partial class RefreshZoxideCacheCommand(WslZoxidePage page) : InvokableCommand
{
    public override string Name => "Refresh Zoxide Cache";

    public override CommandResult Invoke()
    {
        _ = RunRefreshAsync();
        return CommandResult.ShowToast(new ToastArgs
        {
            Message = "Refreshing WSL zoxide cache...",
            Result = CommandResult.Dismiss(),
        });
    }

    private async Task RunRefreshAsync()
    {
        await page.RefreshCacheAsync();
    }
}
