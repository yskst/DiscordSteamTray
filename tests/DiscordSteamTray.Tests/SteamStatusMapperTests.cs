using DiscordSteamTray;
using Xunit;

namespace DiscordSteamTray.Tests;

public sealed class SteamStatusMapperTests
{
    [Theory]
    [InlineData(0, "Offline")]
    [InlineData(1, "Online")]
    [InlineData(2, "Busy")]
    [InlineData(3, "Away")]
    [InlineData(4, "Away")]
    [InlineData(5, "Online")]
    [InlineData(6, "Online")]
    [InlineData(-1, "Offline")]
    [InlineData(7, "Offline")]
    public void Map_ConvertsPersonaState(int personaState, string expected)
    {
        Assert.Equal(Enum.Parse<SteamStatus>(expected), SteamStatusMapper.Map(personaState));
    }

    [Theory]
    [InlineData("Unknown")]
    [InlineData("Offline")]
    [InlineData("Online")]
    [InlineData("Away")]
    [InlineData("Busy")]
    public void Format_ReturnsDisplayLabel(string status)
    {
        Assert.Equal(status, SteamStatusMapper.Format(Enum.Parse<SteamStatus>(status)));
    }
}
