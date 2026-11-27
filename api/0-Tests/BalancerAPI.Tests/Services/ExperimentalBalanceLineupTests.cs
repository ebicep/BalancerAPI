using BalancerAPI.Business.Services;

namespace BalancerAPI.Tests.Services;

public class ExperimentalBalanceLineupTests
{
    [Theory]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    public void GetLineupsNew_ReturnsLineupOfExpectedLength(int teamSize)
    {
        var random = new Random(teamSize * 7919);
        var lineup = ExperimentalBalanceService.GetLineupsNew(teamSize, random);
        Assert.Equal(teamSize, lineup.Length);
    }

    [Fact]
    public void GetLineupsNew_UsesAvengerOrAssassinInRequiredSlotNotBoth()
    {
        var sawAvenger = false;
        var sawAssassin = false;
        for (var seed = 0; seed < 500; seed++)
        {
            var lineup = ExperimentalBalanceService.GetLineupsNew(8, new Random(seed));
            var hasAvenger = lineup.Contains("Avenger");
            var hasAssassin = lineup.Contains("Assassin");
            Assert.True(hasAvenger ^ hasAssassin, $"seed {seed}: expected exactly one of Avenger/Assassin");
            sawAvenger |= hasAvenger;
            sawAssassin |= hasAssassin;
            if (sawAvenger && sawAssassin)
            {
                break;
            }
        }

        Assert.True(sawAvenger && sawAssassin, "Lineup generation should pick Avenger and Assassin over many seeds");
    }
}
