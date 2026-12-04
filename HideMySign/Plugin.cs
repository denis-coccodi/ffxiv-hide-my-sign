using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace HideMySign;

/// <summary>The plugin's entry point: hides or fades the sign over the player's own head.</summary>
public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/hidemysign";

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static INamePlateGui NamePlateGui { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static ICondition Condition { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;

    private readonly Configuration configuration;
    private readonly SignChanger changer;
    private readonly MySign mySign;
    private readonly WindowSystem windows = new("HideMySign");
    private readonly SettingsWindow settings;

    public Plugin()
    {
        configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        changer = new SignChanger(configuration, NamePlateGui, ObjectTable, Condition, GameGui);
        settings = new SettingsWindow(configuration, () =>
        {
            PluginInterface.SavePluginConfig(configuration);
            changer.Refresh();
        });
        windows.AddWindow(settings);
        mySign = new MySign(configuration, Framework, ObjectTable, Condition, ChatGui, DataManager);
        windows.AddWindow(new SignOverlay(configuration, mySign, TextureProvider));
        PluginInterface.UiBuilder.Draw += windows.Draw;
        PluginInterface.UiBuilder.OpenConfigUi += settings.Toggle;
        PluginInterface.UiBuilder.OpenMainUi += settings.Toggle;
        CommandManager.AddHandler(CommandName, new CommandInfo((_, _) => settings.Toggle())
        {
            HelpMessage = "Open the Hide My Sign settings: hide or fade the sign over your own head.",
        });
    }

    public void Dispose()
    {
        CommandManager.RemoveHandler(CommandName);
        PluginInterface.UiBuilder.OpenMainUi -= settings.Toggle;
        PluginInterface.UiBuilder.OpenConfigUi -= settings.Toggle;
        PluginInterface.UiBuilder.Draw -= windows.Draw;
        windows.RemoveAllWindows();
        mySign.Dispose();
        changer.Dispose();
        // Keeps an overlay position dragged but not yet locked.
        PluginInterface.SavePluginConfig(configuration);
    }
}
