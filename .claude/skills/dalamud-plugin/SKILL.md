---
name: dalamud-plugin
description: How Hide My Sign works with Dalamud and the game - the nameplate events that hide or fade the sign, reading which sign is on the player (MarkingController + the Marker sheet), the overlay window, services and Dispose, finding the right API in the installed version, Dalamud's rules, and trying a build in the game. Use when changing anything in the HideMySign project, when Dalamud's API level changes, or when something doesn't behave in the game.
---

# Building on Dalamud

The plugin targets **Dalamud API 15** through `Dalamud.NET.Sdk/15.0.0` (`HideMySign/HideMySign.csproj`), .NET 10. Dalamud raises the API level with most game patches: plugins built for an older level stop loading until they're rebuilt with the new SDK.

## How the plugin works

- **Hiding** (`SignChanger`): `INamePlateGui.OnDataUpdate` fires every frame for every nameplate; on the player's own plate it sets `MarkerIconId = 0`. The game resets that field every frame, so this must stay on the every-frame event, not `OnNamePlateUpdate`.
- **Fading** (`SignChanger`): in `OnPostDataUpdate`, the plate's `AddonNamePlate.NamePlateObjectArray[NamePlateIndex].MarkerIcon` image node gets `SetAlpha`. Nameplate slots are reused for other characters, so the faded slot is remembered and set back to 255 as soon as it no longer shows the player's sign, and on `Dispose`.
- **Which sign the player has** (`MySign`): `MarkingController.Instance()->Markers[i]` holds the object each sign is on; slot `i` is row `i + 1` of the `Marker` sheet (name and icon: rows 1–5 Attack 1–5, 6–8 Bind, 9–10 Ignore, 11–14 shapes, 15–17 Attack 6–8). Read on `IFramework.Update`.
- **Overlay** (`SignOverlay`): a `Window` drawing the sign's game icon (`ITextureProvider.GetFromGameIcon`). Its position is kept in the configuration (`OverlayX`/`OverlayY`), pinned there when locked (click-through, no background, shown only while the player has a sign).

Only the player's own screen changes: markers are server state, and nothing here sends anything to the server.

## Find the API in the installed version, not from memory

Dalamud, Lumina and FFXIVClientStructs change names between versions. Before using a member, look it up in what the build compiles against: `%AppData%\XIVLauncher\addon\Hooks\dev` (`Dalamud.xml`, `FFXIVClientStructs.xml`; undocumented struct fields by reflecting `FFXIVClientStructs.dll` with `MetadataLoadContext`), then let the compiler confirm it.

Order of preference: a **Dalamud service** (`INamePlateGui`), then **FFXIVClientStructs** (`MarkingController`, `AddonNamePlate`), and only as a last resort a raw signature, which breaks on every patch.

## Services and lifecycle

- `Plugin` is the only entry point; services come in through `[PluginService]` static properties and are passed to classes through their constructors.
- **`Dispose` undoes everything the constructor did**, in reverse: command, events, windows, and the faded marker's alpha. Players reload plugins without restarting the game.
- Game memory is only touched on the main thread (nameplate events, `Framework.Update`, drawing).

## Dalamud's rules (dalamud.dev/plugin-publishing/restrictions)

No automation, nothing sent to the game servers, no data about other players collected or sent anywhere. This plugin only changes what the player's own client draws.

## Trying it in the game

1. `dotnet build -c Release`: every local build also copies the plugin to `%LOCALAPPDATA%\HideMySign\DevPlugin` (not in CI). The last build wins, so build the branch the user should try last, and say which one it is.
2. The user's Dalamud points at `%LOCALAPPDATA%\HideMySign\DevPlugin\HideMySign.dll` once; never ask them to change the path.
3. `/xllog` shows the plugin's log; `/xldata` browses the game's sheets.

Say in the pull request whether a change was tried in the game; nothing here can be checked without it.

## Manifest

Name, description, tags, version and icon URL are set in `HideMySign.csproj`. `AssemblyName`/`InternalName` `HideMySign` must never change once released.
