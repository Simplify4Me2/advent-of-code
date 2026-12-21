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
    [InlineData("rrbbyy", 32)]
    [InlineData("rvvvbg", 33)]
    public void FulminatingFarmland_CalculateTotalDistance(string program, int expected)
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        var result = fulminatingFarmland.CalculateTotalDistance(program);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    public void FulminatingFarmland_RearrangeColors(string intialProgram, string rearrangedProgram) 
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        var newColors = fulminatingFarmland.RearrangeColors(intialProgram);

        Assert.Equal(rearrangedProgram, newColors);
    }

    [Theory]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void FulminatingFarmland_RearrangeColors_ValidateTotalDistance(string intialProgram, int totalDistance)
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        var newColors = fulminatingFarmland.RearrangeColors(intialProgram);
        var totalDistanceResult = fulminatingFarmland.CalculateTotalDistance(newColors);

        Assert.Equal(totalDistance, totalDistanceResult);
    }

    [Theory]
    [InlineData('o', "vbgyor", 'o')]
    [InlineData('o', "vbgybr", 'r')]
    [InlineData('o', "vbgybg", 'v')]
    [InlineData('o', "bygybg", 'b')]
    [InlineData('o', "gygygg", 'g')]
    [InlineData('o', "yyyyyy", 'y')]
    public void FulminatingFarmland_FindFurthestInstruction(char currentColor, string program, char expected)
    {
        var fulminatingFarmland = new FulminatingFarmland(_waypoints);

        char nextColor = fulminatingFarmland.FindNextBestColor(currentColor, program);

        Assert.Equal(expected, nextColor);
    }

    //[Theory]
    //[InlineData('o', "roygbv", )]

    //[Theory]
    //[InlineData('o', 'o', 6)]
    //public void FulminatingFarmland_MaximizeDistance(char currentPosition, char instruction, int expectedDistance)
    //{
    //    var fulminatingFarmland = new FulminatingFarmland(_waypoints);

    //    int distance = fulminatingFarmland.OptimizeDistance(currentPosition, instruction);

    //    Assert.Equal(expectedDistance, distance);
    //}
}
