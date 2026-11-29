namespace DiscordSteamTray;

internal enum SteamStatus
{
    Unknown,
    Offline,
    Online,
    Away,
    Busy
}

internal static class SteamStatusMapper
{
    public static SteamStatus Map(int personaState) => personaState switch
    {
        0 => SteamStatus.Offline,
        1 => SteamStatus.Online,
        2 => SteamStatus.Busy,
        3 or 4 => SteamStatus.Away,
        5 or 6 => SteamStatus.Online,
        _ => SteamStatus.Offline
    };

    public static string Format(SteamStatus status) => status switch
    {
        SteamStatus.Online => "Online",
        SteamStatus.Away => "Away",
        SteamStatus.Busy => "Busy",
        SteamStatus.Offline => "Offline",
        _ => "Unknown"
    };
}
