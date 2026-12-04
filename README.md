# Hide My Sign

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for Final Fantasy XIV. When someone puts a sign (Attack 1, Bind 2, …) on your character, it can cover the head marker under it, such as your limit cut number. Hide My Sign hides that sign, or makes it see-through, **only on your screen**: the rest of the party still sees it, and nothing is sent to the server.

So you still know which sign you have, it can show it somewhere else: in a small window you place once, or in chat.

![Hide My Sign](HideMySign/images/icon.png)

## Install

Hide My Sign isn't on Dalamud's official plugin list: you add its plugin repository once, then install it like any other plugin.

1. In the game, type `/xlsettings` and open the **Experimental** tab.
2. Under **Custom Plugin Repositories**, Dalamud first shows a **READ THIS FIRST!** warning: custom repositories aren't checked by the Dalamud team, so only add ones from people you trust. After a few seconds, press **Ok, I have read and understood this warning**.
3. Paste this URL into the empty field, press **+**, and make sure **Enabled** is ticked next to it:
   ```
   https://github.com/denis-coccodi/ffxiv-hide-my-sign/releases/latest/download/repo.json
   ```
   Then press the **Save** button.
4. Type `/xlplugins`, open **All Plugins**, search for **Hide My Sign** and press **Install**.
5. Type `/hidemysign` to open its settings.

Updates arrive like any plugin's, in `/xlplugins`. To remove it, uninstall it there and delete the URL from the repository list.

## Settings

`/hidemysign` (or the gear button in the plugin list) opens them:

- **Hide it** or **Make it see-through**, with an opacity slider.
- **Only inside duties**: leave the sign as usual everywhere else.
- **Show my sign somewhere else**:
  - **In a small window I can place**: your sign's icon, at the size you choose, optionally with its name ("Attack 1"). While unlocked it shows a sample: drag it where you want it, then tick **Lock it in place**. Locked, it can't be moved, clicks go through it, and it only appears while you have a sign.
  - **Say in chat when I'm marked**: "You're marked: Attack 3."

The sign next to your name in the party list is left as it is.

## License

[AGPL-3.0](LICENSE). Building it yourself: [DEVELOPMENT.md](DEVELOPMENT.md).
