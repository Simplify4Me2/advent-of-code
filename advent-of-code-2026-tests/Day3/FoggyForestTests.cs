using advent_of_code_2026_app.Day3;
using System.Collections;

namespace advent_of_code_2026_tests.Day3;

public class ForestMapDataGenerator : IEnumerable<object[]>
{
    private static readonly char[][] _one_square_map_1 = 
    [
        ['#', '.', '.', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '.', '.', '#']
    ];
    private static readonly char[][] _one_square_map_2 =
    [
        ['.', '#', '.', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['.', '#', '.', '.', '#'],
        ['.', '.', '.', '.', '.']
    ];
    private static readonly char[][] _one_square_map_3 =
    [
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['.', '#', '#', '.', '.'],
        ['.', '#', '#', '.', '.'],
        ['.', '.', '.', '.', '.']
    ];
    private static readonly char[][] _one_square_map_4 =
    [
        ['#', '.', '#', '#', '#'],
        ['.', '#', '#', '.', '#'],
        ['#', '#', '.', '#', '#'],
        ['.', '#', '.', '#', '.'],
        ['.', '#', '#', '.', '#']
    ];
    private static readonly char[][] _two_squares_map_1 =
    [
        ['#', '.', '.', '#'],
        ['.', '#', '#', '.'],
        ['.', '#', '#', '.'],
        ['#', '.', '.', '#'],
    ];
    private static readonly char[][] _two_squares_map_2 =
    [
        ['#', '.', '.', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '#', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '#', '.', '#']
    ];
    private static readonly char[][] _two_squares_map_3 =
    [
        ['#', '.', '.', '.', '#', '.', '.'],
        ['.', '.', '.', '.', '.', '.', '.'],
        ['.', '.', '#', '.', '.', '.', '#'],
        ['.', '.', '.', '.', '.', '.', '.'],
        ['#', '.', '.', '.', '#', '.', '.'],
        ['.', '.', '.', '.', '.', '.', '.'],
        ['.', '.', '#', '.', '.', '.', '#']
    ];
    private static readonly char[][] _two_squares_map_4 =
    [
        ['.', '#', '#', '.', '.'],
        ['.', '#', '#', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '#', '#', '.'],
        ['.', '.', '#', '#', '.']
    ];
    private static readonly char[][] _five_squares_map =
    [
        ['#', '.', '#', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '#', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '#', '.', '#']
    ];
    private static readonly char[][] _all_squares_map =
    [
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#']
    ];

    private readonly List<object[]> _data =
    [
        [_one_square_map_1, 1],
        [_one_square_map_2, 1],
        [_one_square_map_3, 1],
        [_one_square_map_4, 1],
        [_two_squares_map_1, 2],
        [_two_squares_map_2, 2],
        [_two_squares_map_3, 2],
        [_two_squares_map_4, 2],
        [_five_squares_map, 5],
        [_all_squares_map, 30],
    ];

    public IEnumerator<object[]> GetEnumerator() => _data.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public class FoggyForestTests
{
    [Theory]
    [ClassData(typeof(ForestMapDataGenerator))]
    public void FoggyForest_CountSquareFormations(char[][] map, int expected)
    {
        int result = FoggyForest.CountSquareFormations(map);

        Assert.Equal(expected, result);
    }
}
