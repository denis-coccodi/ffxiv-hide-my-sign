using Dalamud.Configuration;

namespace HideMySign;

/// <summary>What happens to the sign on the player's own head.</summary>
public enum SignMode
{
    /// <summary>Not drawn at all.</summary>
    Hide,

    /// <summary>Drawn see-through, at <see cref="Configuration.OpacityPercent"/>.</summary>
    Fade,
}

/// <summary>The player's settings, saved by Dalamud between sessions.</summary>
[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    /// <summary>Whether the plugin changes the sign at all.</summary>
    public bool Enabled { get; set; } = true;

    public SignMode Mode { get; set; } = SignMode.Hide;

    /// <summary>How visible the sign stays in <see cref="SignMode.Fade"/>: 0 (invisible) to 100 (as the game draws it).</summary>
    public int OpacityPercent { get; set; } = 30;

    /// <summary>Only inside duties; the sign looks as usual elsewhere.</summary>
    public bool OnlyInDuties { get; set; }

    /// <summary>Show the sign on the player in a small window of its own, while they have one.</summary>
    public bool ShowOverlay { get; set; } = true;

    /// <summary>The overlay's icon size, in pixels.</summary>
    public int OverlaySize { get; set; } = 64;

    /// <summary>Write the sign's name ("Attack 1") under the overlay's icon.</summary>
    public bool OverlayShowName { get; set; }

    /// <summary>Locked: click-through, no background, and hidden while there's no sign. Unlocked: can be dragged.</summary>
    public bool OverlayLocked { get; set; }

    /// <summary>Where the overlay's top-left corner goes on screen, kept from where the player last dragged it.</summary>
    public float OverlayX { get; set; } = 200;

    /// <inheritdoc cref="OverlayX"/>
    public float OverlayY { get; set; } = 200;

    /// <summary>Say in chat which sign the player was just given.</summary>
    public bool ChatWhenMarked { get; set; }

    /// <summary>Whether the settings apply now: switched on, and inside a duty if that's asked.</summary>
    public bool Applies(bool inDuty) => Enabled && (!OnlyInDuties || inDuty);
}
