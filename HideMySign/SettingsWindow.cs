using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;

namespace HideMySign;

/// <summary>The settings window: opened from the plugin list's gear button or with /hidemysign.</summary>
internal sealed class SettingsWindow : Window
{
    private readonly Configuration configuration;
    private readonly Action changed;

    public SettingsWindow(Configuration configuration, Action changed)
        : base("Hide My Sign###HideMySignSettings")
    {
        this.configuration = configuration;
        this.changed = changed;
        Size = new Vector2(360, 0);
        SizeCondition = ImGuiCond.FirstUseEver;
        Flags = ImGuiWindowFlags.AlwaysAutoResize;
    }

    public override void Draw()
    {
        var enabled = configuration.Enabled;
        if (ImGui.Checkbox("Change the sign over my head", ref enabled))
        {
            Set(() => configuration.Enabled = enabled);
        }

        ImGui.TextWrapped("Only on your screen: the rest of the party still sees it.");
        ImGui.Spacing();

        using (ImRaii.Disabled(!configuration.Enabled))
        {
            Choice(SignMode.Hide, "Hide it");
            Choice(SignMode.Fade, "Make it see-through");

            using (ImRaii.Disabled(configuration.Mode != SignMode.Fade))
            {
                var opacity = configuration.OpacityPercent;
                ImGui.SetNextItemWidth(200);
                if (ImGui.SliderInt("Opacity", ref opacity, 0, 100, "%d%%"))
                {
                    Set(() => configuration.OpacityPercent = opacity);
                }
            }

            ImGui.Spacing();
            var onlyInDuties = configuration.OnlyInDuties;
            if (ImGui.Checkbox("Only inside duties", ref onlyInDuties))
            {
                Set(() => configuration.OnlyInDuties = onlyInDuties);
            }

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.TextUnformatted("Show my sign somewhere else:");
            DrawOverlay();

            var chat = configuration.ChatWhenMarked;
            if (ImGui.Checkbox("Say in chat when I'm marked", ref chat))
            {
                Set(() => configuration.ChatWhenMarked = chat);
            }
        }
    }

    private void DrawOverlay()
    {
        var show = configuration.ShowOverlay;
        if (ImGui.Checkbox("In a small window I can place", ref show))
        {
            Set(() => configuration.ShowOverlay = show);
        }

        using var indent = ImRaii.PushIndent();
        using var disabled = ImRaii.Disabled(!configuration.ShowOverlay);
        var size = configuration.OverlaySize;
        ImGui.SetNextItemWidth(200);
        if (ImGui.SliderInt("Size", ref size, 16, 256, "%d px"))
        {
            Set(() => configuration.OverlaySize = size);
        }

        var showName = configuration.OverlayShowName;
        if (ImGui.Checkbox("Write its name too (Attack 1)", ref showName))
        {
            Set(() => configuration.OverlayShowName = showName);
        }

        var locked = configuration.OverlayLocked;
        if (ImGui.Checkbox("Lock it in place", ref locked))
        {
            Set(() => configuration.OverlayLocked = locked);
        }

        ImGui.TextWrapped(configuration.OverlayLocked
            ? "Locked: clicks go through it, and it only shows while you have a sign."
            : "Unlocked: it shows a sample now; drag it where you want it, then lock it.");
    }

    private void Choice(SignMode mode, string label)
    {
        if (ImGui.RadioButton(label, configuration.Mode == mode))
        {
            Set(() => configuration.Mode = mode);
        }
    }

    private void Set(Action change)
    {
        change();
        changed();
    }
}
