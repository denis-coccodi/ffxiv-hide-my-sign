# Hide My Sign

A Dalamud plugin for Final Fantasy XIV that hides the sign (Attack 1, Bind 2, …) placed on your own character, or makes it see-through, so head markers such as limit cut numbers stay readable. Only your screen changes: the rest of the party still sees the sign, and nothing is sent to the server.

`/hidemysign` opens the settings:

- **Hide it** or **Make it see-through** (with an opacity slider).
- **Only inside duties**: leave the sign as usual elsewhere.
- **Show my sign somewhere else**, so you still know your number without targeting yourself:
  - **In a small window I can place**: your sign's icon (and, if you like, its name, "Attack 1") at the size you choose. Unlocked, it shows a sample to drag into place; **Lock it in place** makes it click-through and fixed, with no background, shown only while you have a sign.
  - **Say in chat when I'm marked**: "You're marked: Attack 3."

The sign next to your name in the party list is left alone.

## Development

Needs the .NET 10 SDK and XIVLauncher with Dalamud installed (the build uses its dev files in `%AppData%\XIVLauncher\addon\Hooks\dev`).

```
dotnet build -c Release
dotnet format --verify-no-changes
```

Warnings are build errors. The first build sets up two git hooks: Conventional Commits messages, and both checks above before every push. Changes go through pull requests to `main` (see [CLAUDE.md](CLAUDE.md)); a tag `vX.Y.Z.W` on `main` releases that version (`.github/workflows/release.yaml`, `tools/New-RepoJson.ps1`).

### Try a development build

Every local build also copies the plugin to `%LOCALAPPDATA%\HideMySign\DevPlugin`; a [test run](https://github.com/denis-coccodi/ffxiv-hide-my-sign/actions/workflows/test.yaml) has one to download too. In the game, add `%LOCALAPPDATA%\HideMySign\DevPlugin\HideMySign.dll` written out in full (e.g. `C:\Users\<you>\AppData\Local\HideMySign\DevPlugin\HideMySign.dll`) under `/xlsettings` → Experimental → Dev Plugin Locations, press **+** and save, then enable it in `/xlplugins` → Dev Tools → Installed Dev Plugins, with its automatic reloading on.

## License

[AGPL-3.0](LICENSE).
