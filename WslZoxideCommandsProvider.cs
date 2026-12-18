using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WslZoxideCmdPal;

public sealed partial class WslZoxideCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands = [];

    public WslZoxideCommandsProvider()
    {
        DisplayName = "WSL Zoxide";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
    }

    public override ICommandItem[] TopLevelCommands() => _commands;
}
