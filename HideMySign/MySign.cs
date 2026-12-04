using Dalamud.Game.ClientState.Conditions;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Lumina.Excel.Sheets;

namespace HideMySign;

/// <summary>A sign as the game data describes it: "Attack 1" and its icon.</summary>
internal sealed record SignInfo(string Name, uint Icon);

/// <summary>Follows which sign, if any, is on the player's own character, and says so in chat when it changes.</summary>
internal sealed unsafe class MySign : IDisposable
{
    private const string NamePrefix = "Target to ";

    private readonly Configuration configuration;
    private readonly IFramework framework;
    private readonly IObjectTable objectTable;
    private readonly ICondition condition;
    private readonly IChatGui chatGui;

    // MarkingController.Markers slot i is the Marker sheet's row i + 1 (row 0 is empty).
    private readonly SignInfo[] signs;

    public MySign(
        Configuration configuration, IFramework framework, IObjectTable objectTable, ICondition condition,
        IChatGui chatGui, IDataManager dataManager)
    {
        this.configuration = configuration;
        this.framework = framework;
        this.objectTable = objectTable;
        this.condition = condition;
        this.chatGui = chatGui;
        signs = [.. dataManager.GetExcelSheet<Marker>().Where(row => row.RowId > 0).Select(row =>
        {
            var name = row.Name.ExtractText();
            return new SignInfo(name.StartsWith(NamePrefix, StringComparison.Ordinal) ? name[NamePrefix.Length..] : name,
                (uint)row.Icon);
        })];
        framework.Update += OnUpdate;
    }

    /// <summary>The sign on the player now, or null.</summary>
    public SignInfo? Current { get; private set; }

    /// <summary>Whether the settings apply here (always, or only inside duties).</summary>
    public bool Applies => configuration.Applies(condition[ConditionFlag.BoundByDuty]);

    /// <summary>A sign to show while the overlay is being placed.</summary>
    public SignInfo Sample => signs.Length > 0 ? signs[0] : new SignInfo("Attack 1", 61201);

    public void Dispose() => framework.Update -= OnUpdate;

    private void OnUpdate(IFramework _)
    {
        var now = Read();
        if (now == Current)
        {
            return;
        }

        Current = now;
        if (now is not null && configuration.ChatWhenMarked && Applies)
        {
            chatGui.Print($"You're marked: {now.Name}.", "Hide My Sign");
        }
    }

    private SignInfo? Read()
    {
        var controller = MarkingController.Instance();
        if (controller == null || objectTable.LocalPlayer is not { } me)
        {
            return null;
        }

        var markers = controller->Markers;
        for (var i = 0; i < markers.Length && i < signs.Length; i++)
        {
            if ((ulong)markers[i] == me.GameObjectId)
            {
                return signs[i];
            }
        }

        return null;
    }
}
