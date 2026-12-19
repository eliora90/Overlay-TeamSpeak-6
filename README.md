# TeamSpeak 6 Overlay for Windows

**English** · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**See who’s talking in TeamSpeak 6 without switching away from your game.** TS6 Overlay shows the people in your current voice channel. A colored outline and bold name identify each speaker, even when two people talk at once. Red icons show a muted microphone or muted audio.

**[Download the latest Windows x64 release](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [MIT license](LICENSE)

**Compatibility** · Windows 10 and 11 x64. Works with the **TeamSpeak 6.0.0-beta5.3** desktop client. This independent project supports **10 interface languages**. This guide covers overlay v1.1.1.

![TeamSpeak 6 voice overlay with a highlighted speaker and muted teammate at three background transparency levels](assets/screenshots/teamspeak-6-overlay.png)

*In this example Astra is speaking. Vega has muted both the microphone and audio. Only the background changes at 0%, 48% and 100% transparency.*

## Set up the TS6 overlay

1. Open TeamSpeak 6 on the same PC, connect to a server and join a voice channel. Only the person who wants to see the overlay needs to install it.
2. Enable **Settings → Remote Apps** in TeamSpeak and note the local port. TS6 Overlay defaults to **5899**. If an app such as Stream Deck already uses another TS6 port, enter that port in TS6 Overlay under **Application**.
3. Download the EXE from **Assets**, save it in a permanent folder and run it. The Windows build includes .NET. Approve **TS6 Overlay** in TeamSpeak when prompted. No bot or server administrator access is required.
4. Right-click the TS6 Overlay tray icon and open **Settings**. Each new build starts in English. Pick a language at the top and select **Save** to remember it for that build.

**Move the overlay.** With settings open, drag any name on your desktop to move the entire list. Releasing the mouse saves the position immediately, even if you later cancel other edits. Closing settings restores the previous lock mode.

Press `Alt+T` or double-click the tray icon to show or hide the overlay. With settings closed, choose **Move overlay (unlock)** from the tray, drag a visible name, then choose **Lock overlay (click-through)**. With click-through enabled, mouse clicks reach the game.

## Choose what appears in game

- Show everyone or select **Only speakers**. For a clear screen between conversations, also turn off **Show status messages in game** under **Application**.
- Choose left or right alignment, avatar position, font size and minimum panel width. New arrivals briefly flash blue. The design reserves room for bold text so the avatar and outline stay in place when speech starts.
- Under **Overlay** → **Colors**, choose the text, speaker and background colors. **Capsule transparency** changes only the fill. At 100%, names, outlines, avatars and mute icons remain visible. **Reset colors** restores the original colors and transparency.
- Visual changes appear immediately in the preview and on the live overlay. **Save** keeps the window open. **Cancel**, Esc or closing the window discards only edits made since the last save.

![English Overlay tab with a preview of speaker highlighting, avatars and color settings](assets/screenshots/en-overlay.png)

## Show a name next to a nickname

Each player who wants a name displayed can click their own nickname in TeamSpeak, select the pencil icon and enter a name such as `Alex` in the client's **Description** field. Save with **Done**.

In TS6 Overlay, choose **Overlay** → **Names** → **Nick + real name from description**. The overlay displays `Nickname (Alex)` when the description is available. An empty field leaves just the nickname. If the name does not appear, confirm the change was saved and reconnect to the voice server. Names come from TeamSpeak, never from Steam or a contacts list.

## Connection, hotkey and updates

The **Application** tab contains the TeamSpeak port, hotkey, Windows auto-start, click-through and update preferences. Both tabs show the connection status. Save to apply changes to the port, hotkey or auto-start.

Select **Check for updates** to compare your build with the latest stable GitHub release. **Check for updates at startup** is optional and off by default. When an update is available, a notice appears in the tray menu and in settings. Select **Open GitHub**, download the EXE, quit the old copy via **Exit** and replace the file. The app never downloads or installs an update automatically.

![English Application tab showing the TS6 port, hotkey and GitHub update check](assets/screenshots/en-application.png)

### Local data

Settings, protected authorization keys and cached avatars stay in `%LocalAppData%\TS6Overlay\`. Keep this folder private. Removing the EXE leaves the folder intact.

**Upgrading from an earlier release?** Disable auto-start in the old copy if enabled, then quit it from the tray. Version 1.1.1 uses a new profile and may ask you to authorize **TS6 Overlay** in TeamSpeak. To keep your preferences, copy only `config.json` from the previous profile into the new folder before the first launch. Leave the old key and avatars behind.

## Building from source

You need the **.NET 8 SDK**. From the repository root:

```powershell
dotnet publish src/TS6Overlay/TS6Overlay.csproj -c Release -r win-x64 --self-contained true -o publish
```

The resulting file is `publish\TS6Overlay.exe`. This is a WinForms application. `EnableWindowsTargeting` allows a Linux build, but **the UI and gameplay behavior must be checked on Windows**. In Visual Studio, open `src/TS6Overlay/TS6Overlay.csproj`.

To test the protocol against a local TeamSpeak mock instead of a real client:

```powershell
dotnet run --project src/TS6Harness/TS6Harness.csproj -c Release
```

The harness checks translations, update behavior with simulated GitHub responses, channel membership, overlapping speakers, events from another server and disconnects. With multiple servers, the overlay follows the first connection in the snapshot. Test the WinForms UI separately on Windows.

## Troubleshooting

- **“Waiting for TeamSpeak”** — TS6 must run on the **same PC**, Remote Apps must be enabled, and both ports must match. It connects over `127.0.0.1`. The server needs no port forwarding.
- **“Waiting for permission”** — approve the request in TS6. If the app is already authorized, check that TS6 itself is connected to a voice server. There may be no new permission request.
- **“Connect to a server” / empty list** — join the voice server and the intended channel in TS6. The overlay retries its connection to obtain a channel snapshot after you join.
- **Name is clipped** — check minimum panel width, font size and Windows scaling. The window expands for names and loaded avatars, up to the screen width.
- **Not visible over a game** — first test it on the desktop, then try a windowed or borderless game. Ordinary windows may not appear over every exclusive full-screen mode.
- **Cannot drag it** — unlock via the tray and drag a visible name. Lock it again after moving.

## Status and distribution

`dist/`, `bin/`, `obj/` and user configuration are excluded from Git. The Windows EXE is distributed as a release asset.

Before publishing, set the version in `src/Directory.Build.props` and publish a stable release on GitHub with the matching tag `vX.Y.Z`. The update checker needs a published release. A tag alone is insufficient.

## Privacy notes

- The overlay connects to the TeamSpeak client on `127.0.0.1` and sends no telemetry.
- Checking for updates manually or enabling startup checks requests release information over HTTPS from the public GitHub API. The request excludes the TeamSpeak key, participant names and local preferences.
- Participant avatars use ordinary `http` or `https` addresses, have a 4 MB limit and are cached under `%LocalAppData%\TS6Overlay\avatars\`.
- Windows protects the TeamSpeak authorization key with DPAPI for your user account. Each Remote Apps port has its own key file. The overlay sends the key only to the local port you select. Never share it.
- Enabling auto-start writes the executable path to `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`. Disable the option to remove it.
- The overlay reads only the TeamSpeak data an authorized Remote Apps connection provides. It does not read game memory, inject into games, or capture your screen.

## License

Released under the [MIT License](LICENSE).

The original overlay was built with vibe coding in Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). The v1.1.1 update was developed in Codex with ChatGPT 6.3-Astra.

## Support the project

If the overlay helps you and you’d like to say thanks, you can leave a tip. Please check the coin and network before sending.

**ETH · Ethereum**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```

**BTC · Bitcoin**

```
bc1q89lj338xc7m76s92mmem7am0pfa59mchcmu7ze
```

**TRX · TRON**

```
TDRiD5UBuSNdTcpq2YUsLY7ap5ePRgQNTd
```

**BNB · BNB Smart Chain (BSC)**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```
