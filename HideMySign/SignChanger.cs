using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Gui.NamePlate;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI;

namespace HideMySign;

/// <summary>
/// Hides or fades the sign (target marker) over the player's own head. Only this client's drawing changes: the
/// marker itself stays on the server, so the rest of the party still sees it.
/// </summary>
internal sealed unsafe class SignChanger : IDisposable
{
    private const byte FullAlpha = 255;

    private readonly Configuration configuration;
    private readonly INamePlateGui namePlateGui;
    private readonly IObjectTable objectTable;
    private readonly ICondition condition;
    private readonly IGameGui gameGui;

    // The nameplate slot whose marker this plugin made see-through: slots are reused for other characters, so it is
    // made opaque again as soon as it no longer shows the player's own sign.
    private int fadedIndex = -1;

    public SignChanger(
        Configuration configuration, INamePlateGui namePlateGui, IObjectTable objectTable, ICondition condition,
        IGameGui gameGui)
    {
        this.configuration = configuration;
        this.namePlateGui = namePlateGui;
        this.objectTable = objectTable;
        this.condition = condition;
        this.gameGui = gameGui;
        // Every frame and every nameplate: the game resets the marker icon each frame.
        namePlateGui.OnDataUpdate += OnDataUpdate;
        namePlateGui.OnPostDataUpdate += OnPostDataUpdate;
    }

    /// <summary>Redraws the nameplates after a settings change, so it shows at once.</summary>
    public void Refresh() => namePlateGui.RequestRedraw();

    public void Dispose()
    {
        namePlateGui.OnDataUpdate -= OnDataUpdate;
        namePlateGui.OnPostDataUpdate -= OnPostDataUpdate;
        var addon = gameGui.GetAddonByName("NamePlate").Address;
        if (addon != 0)
        {
            Restore((AddonNamePlate*)addon);
        }

        namePlateGui.RequestRedraw();
    }

    private bool Active(SignMode mode) =>
        configuration.Mode == mode && configuration.Applies(condition[ConditionFlag.BoundByDuty]);

    private INamePlateUpdateHandler? OwnPlate(IReadOnlyList<INamePlateUpdateHandler> handlers)
    {
        if (objectTable.LocalPlayer is not { } me)
        {
            return null;
        }

        foreach (var handler in handlers)
        {
            if (handler.GameObjectId == me.GameObjectId)
            {
                return handler;
            }
        }

        return null;
    }

    private void OnDataUpdate(INamePlateUpdateContext context, IReadOnlyList<INamePlateUpdateHandler> handlers)
    {
        if (Active(SignMode.Hide) && OwnPlate(handlers) is { } own)
        {
            own.MarkerIconId = 0;
        }
    }

    private void OnPostDataUpdate(INamePlateUpdateContext context, IReadOnlyList<INamePlateUpdateHandler> handlers)
    {
        var addon = (AddonNamePlate*)context.AddonAddress;
        if (addon == null)
        {
            return;
        }

        var own = Active(SignMode.Fade) ? OwnPlate(handlers) : null;
        var index = own is { MarkerIconId: not 0 } ? own.NamePlateIndex : -1;
        if (index != fadedIndex)
        {
            Restore(addon);
        }

        if (index < 0)
        {
            return;
        }

        var marker = addon->NamePlateObjectArray[index].MarkerIcon;
        if (marker != null)
        {
            marker->AtkResNode.SetAlpha((byte)(Math.Clamp(configuration.OpacityPercent, 0, 100) * FullAlpha / 100));
            fadedIndex = index;
        }
    }

    private void Restore(AddonNamePlate* addon)
    {
        if (fadedIndex >= 0 && addon->NamePlateObjectArray[fadedIndex].MarkerIcon is var marker && marker != null)
        {
            marker->AtkResNode.SetAlpha(FullAlpha);
        }

        fadedIndex = -1;
    }
}
