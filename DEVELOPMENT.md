# Developing Hide My Sign

For building and changing the plugin. Players only need the [README](README.md).

## Build

Needs the .NET 10 SDK and XIVLauncher with Dalamud installed (the build uses its dev files in `%AppData%\XIVLauncher\addon\Hooks\dev`).

```
dotnet build -c Release
dotnet format --verify-no-changes
```

Warnings are build errors, with .NET's recommended analyzers and a list of banned APIs (`BannedSymbols.txt`). The first build sets up two git hooks: Conventional Commits messages, and both checks above before every push.

## Try a development build

1. Build it: every local build, from any branch or worktree, also copies the plugin to `%LOCALAPPDATA%\HideMySign\DevPlugin`. Or download the `HideMySign` artifact from a [test run](https://github.com/denis-coccodi/ffxiv-hide-my-sign/actions/workflows/test.yaml).
2. In the game, open `/xlsettings` → Experimental → Dev Plugin Locations and add the path to the DLL itself, written out in full (e.g. `C:\Users\<you>\AppData\Local\HideMySign\DevPlugin\HideMySign.dll`). Press **+**, then save. Don't install the released plugin at the same time.
3. Enable it in `/xlplugins` → Dev Tools → Installed Dev Plugins, and turn on its automatic reloading.

## Changes and releases

Changes go through pull requests to `main`; see [CLAUDE.md](CLAUDE.md). A tag `vX.Y.Z.W` on `main` releases that version (`.github/workflows/release.yaml`, `tools/New-RepoJson.ps1`).
