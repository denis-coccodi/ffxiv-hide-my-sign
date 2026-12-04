using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;

namespace HideMySign;

/// <summary>
/// A small window showing the sign on the player, wherever they put it, while the sign over their head is hidden or
/// faded. Unlocked, it shows a sample so it can be dragged into place.
/// </summary>
internal sealed class SignOverlay : Window
{
    private const ImGuiWindowFlags Always = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoScrollbar
        | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav
        | ImGuiWindowFlags.NoDocking;

    private readonly Configuration configuration;
    private readonly MySign mySign;
    private readonly ITextureProvider textures;

    public SignOverlay(Configuration configuration, MySign mySign, ITextureProvider textures)
        : base("Hide My Sign overlay###HideMySignOverlay", Always)
    {
        this.configuration = configuration;
        this.mySign = mySign;
        this.textures = textures;
        IsOpen = true;
        RespectCloseHotkey = false;
        ShowCloseButton = false;
    }

    public override bool DrawConditions() =>
        configuration.Enabled && configuration.ShowOverlay && (!configuration.OverlayLocked || (mySign.Current is not null && mySign.Applies));

    public override void PreDraw()
    {
        Flags = Always;
        // Always at the saved spot: pinned there when locked; when unlocked it starts there and can be dragged away.
        Position = new Vector2(configuration.OverlayX, configuration.OverlayY);
        PositionCondition = configuration.OverlayLocked ? ImGuiCond.Always : ImGuiCond.Appearing;
        if (configuration.OverlayLocked)
        {
            Flags |= ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoInputs;
        }
    }

    public override void Draw()
    {
        var sign = mySign.Current ?? mySign.Sample;
        var size = Math.Clamp(configuration.OverlaySize, 16, 256);
        var icon = textures.GetFromGameIcon(new GameIconLookup(sign.Icon)).GetWrapOrEmpty();
        ImGui.Image(icon.Handle, new Vector2(size, size));
        if (configuration.OverlayShowName)
        {
            ImGui.SetWindowFontScale(Math.Max(1f, size / 48f));
            ImGui.TextUnformatted(sign.Name);
            ImGui.SetWindowFontScale(1f);
        }

        if (!configuration.OverlayLocked)
        {
            ImGui.TextUnformatted("Drag me, then lock me");
            // Kept as it's dragged; saved when the player locks it (or the plugin unloads).
            var position = ImGui.GetWindowPos();
            configuration.OverlayX = position.X;
            configuration.OverlayY = position.Y;
        }
    }
}
