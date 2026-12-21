using advent_of_code_2026_app.Day2;

namespace advent_of_code_2026_tests.Day2;

public class FulminatingFarmlandTests
{
    private static readonly string _waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";

    [Theory]
    [InlineData('o', 0, 1)]
    [InlineData('b', 1, 3)]
    [InlineData('b', 4, 6)]
    [InlineData('v', 10, 1)]
    [InlineData('b', 11, 5)]
    public void FulminatingFarmland_FindTraveledDistance(char instruction, int stepCount, int expected)
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        int result = fulminatingFarmland.FindTraveledDistance(instruction, stepCount);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("o", 1)]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void FulminatingFarmland_CalculateTotalDistance(string program, int expected)
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        var result = fulminatingFarmland.CalculateTotalDistance(program);

        Assert.Equal(expected, result);
    }
}
