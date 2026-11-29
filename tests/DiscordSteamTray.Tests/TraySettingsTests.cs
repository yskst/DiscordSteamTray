using DiscordSteamTray;
using Xunit;

namespace DiscordSteamTray.Tests;

public sealed class TraySettingsTests
{
    [Fact]
    public void Create_TrimsCredentialsAndParsesIdentifiers()
    {
        TraySettings settings = TraySettings.Create(
            "  discord-token ",
            "123",
            "456",
            " steam-key ",
            "789",
            startWithWindows: true);

        Assert.Equal("discord-token", settings.DiscordBotToken);
        Assert.Equal(123UL, settings.DiscordGuildId);
        Assert.Equal(456UL, settings.DiscordUserId);
        Assert.Equal("steam-key", settings.SteamApiKey);
        Assert.Equal(789UL, settings.SteamId64);
        Assert.True(settings.StartWithWindows);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_RejectsMissingRequiredCredentials(string missingValue)
    {
        FormatException discordException = Assert.Throws<FormatException>(() =>
            TraySettings.Create(missingValue, "1", "2", "steam-key", "3", false));
        FormatException steamException = Assert.Throws<FormatException>(() =>
            TraySettings.Create("discord-token", "1", "2", missingValue, "3", false));

        Assert.Contains("is required", discordException.Message);
        Assert.Contains("is required", steamException.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("not-an-id")]
    [InlineData("18446744073709551616")]
    public void Create_RejectsInvalidGuildId(string id)
    {
        FormatException exception = Assert.Throws<FormatException>(() =>
            TraySettings.Create("discord-token", id, "2", "steam-key", "3", false));

        Assert.Contains("Discord Guild ID", exception.Message);
    }

    [Fact]
    public void Create_RejectsZeroTargetUserId()
    {
        FormatException exception = Assert.Throws<FormatException>(() =>
            TraySettings.Create("discord-token", "1", "0", "steam-key", "3", false));

        Assert.Contains("Target Discord User ID", exception.Message);
    }

    [Fact]
    public void Create_RejectsZeroSteamId64()
    {
        FormatException exception = Assert.Throws<FormatException>(() =>
            TraySettings.Create("discord-token", "1", "2", "steam-key", "0", false));

        Assert.Contains("SteamID64", exception.Message);
    }
}
