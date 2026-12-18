using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using WslZoxideCmdPal.Pages;

namespace WslZoxideCmdPal;

public sealed partial class WslZoxideCommandsProvider : CommandProvider
{
    private readonly WslZoxideSettings _settings = new();
    private readonly WslZoxidePage _zoxidePage;
    private readonly ICommandItem[] _commands;

    public WslZoxideCommandsProvider()
    {
        DisplayName = "WSL Zoxide";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Settings = _settings.Settings;

        _zoxidePage = new WslZoxidePage(_settings);

        _commands =
        [
            new CommandItem(_zoxidePage)
            {
                Title = "WSL Zoxide (Alacritty)",
                Subtitle = "Search WSL2 directories via zoxide",
            },
            new CommandItem(new RefreshZoxideCacheCommand(_zoxidePage))
            {
                Title = "WSL Zoxide: Refresh Cache",
                Subtitle = "Force-sync directories from WSL2",
            }
        ];
    }

    public override ICommandItem[] TopLevelCommands() => _commands;
}
