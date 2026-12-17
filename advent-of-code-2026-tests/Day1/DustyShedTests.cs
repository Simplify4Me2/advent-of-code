using advent_of_code_2026_app.Day1;

namespace advent_of_code_2026_tests.Day1;

public class DustyShedTests
{
    private readonly List<int> _input = new() { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 };

    [Fact]
    public void ExtractMostCommonIDsMultiplied()
    {
        var input = new[] { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 };

        var result = DustyShed.ExtractMostCommonIDsMultiplied(_input);

        Assert.Equal(57 * 43 * 76, result);
    }

    [Fact]
    public void ExtractLeastCommonIDsMultiplied()
    {
        var input = new[] { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 };

        var result = DustyShed.ExtractLeastCommonIDsMultiplied(_input);

        Assert.Equal(45 * 78 * 55, result);
    }
}
