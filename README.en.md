# Discord Steam Tray

A .NET 10 Windows Forms application that displays Discord and Steam presence in the Windows notification area. It runs without a main window, monitors Discord through a bot account, and polls the Steam Web API.

This project is licensed under the [MIT License](./LICENSE).

## Project structure

- `src\DiscordSteamTray\`: application and project file
- `src\DiscordSteamTray\Application\`: application startup and tray lifecycle
- `src\DiscordSteamTray\Configuration\`: settings model and encrypted persistence
- `src\DiscordSteamTray\Platform\`: Windows-specific features (launch at sign-in)
- `src\DiscordSteamTray\Services\`: Steam persona-state mapping
- `src\DiscordSteamTray\UI\`: settings and help windows
- `tests\DiscordSteamTray.Tests\`: unit tests

## Important: Windows SmartScreen warning on first launch

The distributed executable is not code-signed, so Windows may show **"Windows protected your PC"** the first time you run it. This warning means Windows Defender SmartScreen could not verify the publisher.

Download the executable from the [official GitHub Releases](https://github.com/yskst/DiscordSteamTray/releases). On the warning screen, select **More info**, verify the file name, and select **Run** only if you trust the source. Do not run it or disable security protections if you cannot verify its source or antivirus software detects a threat.

## Prerequisites and setup

1. Install the .NET 10 SDK if you intend to build or run the project from source.
2. Create a bot in the [Discord Developer Portal](https://discord.com/developers/applications). Enable **Presence Intent** and **Server Members Intent**. Under **OAuth2 > URL Generator**, select the `bot` scope, open the generated URL, and invite the bot to the target guild. Your Discord account needs Manage Server permission. The bot must share a guild with the user you want to monitor.
3. Obtain a Steam Web API key from the [Steam Web API Key page](https://steamcommunity.com/dev/apikey) and the target account's SteamID64. The Steam profile must be visible to the API.
4. Launch the application. On first run, click **How to find these values** in the settings window to see the in-app instructions. The settings window also has links to the official credential pages. For the Steam API key's Domain Name, enter `localhost` because this is a local desktop app. The app does not retrieve credentials or browser login data automatically.

Settings are encrypted with Windows DPAPI for the current Windows user and stored at `%LOCALAPPDATA%\DiscordSteamTray\settings.dat`. Run the app under the same Windows account used to configure it. Bot tokens and API keys should be kept private.

Discord Invisible is shown as Offline. Steam persona states 4 (Snooze) maps to Away, while states 5/6 map to Online.

## Run and publish

Run from source:

```powershell
dotnet run --project .\src\DiscordSteamTray\DiscordSteamTray.csproj
```

Build the Release configuration:

```powershell
dotnet build .\src\DiscordSteamTray\DiscordSteamTray.csproj -c Release
```

Output: `src\DiscordSteamTray\bin\Release\net10.0-windows\DiscordSteamTray.exe`

Run unit tests:

```powershell
dotnet test .\tests\DiscordSteamTray.Tests\DiscordSteamTray.Tests.csproj -c Release
```

Publish a self-contained, single-file Windows x64 executable:

```powershell
dotnet publish .\src\DiscordSteamTray\DiscordSteamTray.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:DebugType=None -o .\publish
```

Run `publish\DiscordSteamTray.exe` directly. The published executable is self-contained and does not require the .NET SDK. Use the tray icon's context menu to refresh statuses, open settings, or exit. Saving changed settings restarts the app to apply them. Enable **Start automatically when I sign in to Windows** in settings to launch it at sign-in for the current Windows user; administrator privileges are not required.

GitHub Actions runs the unit tests and publishes the Windows x64 executable on pushes to `main`, pull requests targeting `main`, and manual runs from the Actions tab. After a successful run, download `DiscordSteamTray-win-x64` from the run's Artifacts section.

### Creating a GitHub Release

A release is created after a successful Windows build only when a SemVer tag such as `v1.2.3` is pushed. Release notes are taken from the matching section in [CHANGELOG.md](./CHANGELOG.md), and the published executable is attached.

1. Move the release changes from `Unreleased` into a version heading such as `## [1.2.3] - YYYY-MM-DD` in `CHANGELOG.md` (tag `v1.2.3` maps to heading `1.2.3`).
2. Commit and push the changelog update to `main`.
3. Push the version tag:

```powershell
git tag v1.2.3
git push origin v1.2.3
```

Pull requests, regular pushes to `main`, and manual workflow runs build the executable but do not create a release.

## Troubleshooting

If `dotnet run` reports `No .NET SDKs were found`, install the **.NET 10 SDK for Windows x64** (the runtime alone is not sufficient). Open a new terminal and verify that `dotnet --list-sdks` lists a `10.0.xxx` SDK before running the command again. If you are using the published application, launch `publish\DiscordSteamTray.exe` directly instead of using `dotnet run`.
