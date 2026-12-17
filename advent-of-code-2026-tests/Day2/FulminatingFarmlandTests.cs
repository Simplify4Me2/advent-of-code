using advent_of_code_2026_app.Day2;

namespace advent_of_code_2026_tests.Day2;

public class FulminatingFarmlandTests
{
    private static readonly string _waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";

    [Fact]
    public void FulminatingFarmland_Waypoints_ToArray()
    {
        var result = FulminatingFarmland.WaypointsToArray(_waypoints);
        Assert.Equal(48, result.Length);
        Assert.Equal("r", result[0]);
        Assert.Equal("o", result[1]);
        Assert.Equal("y", result[2]);
        Assert.Equal("g", result[3]);
        Assert.Equal("b", result[4]);
        Assert.Equal("v", result[5]);
        Assert.Equal("r", result[6]);
        Assert.Equal("o", result[7]);
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void FulminatingFarmland_CalculateDistance(string program, int expected)
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        var result = fulminatingFarmland.CalculateDistance(program);

        Assert.Equal(expected, result);
    }
}
