namespace advent_of_code_2026_app.Day1;

public static class DustyShed
{
    public static IEnumerable<int> ReadInput()
    {
        // Read the input from the sample-input.txt file in the Day1 folder
        string? line;
        List<int> input = new List<int>();
        try
        {
            StreamReader sr = new("D:\\Git\\advent-of-code\\advent-of-code-2026-app\\Day1\\input.txt");
            line = sr.ReadLine();

            while (line != null)
            {
                line = sr.ReadLine();

                if (int.TryParse(line, out int number))
                {
                    input.Add(number);
                }
                else
                {
                    Console.WriteLine("Failed to parse the line as an integer.");
                }
            }
        }
        catch (Exception)
        {

            throw;
        }

        return input;
    }

    public static int ExtractMostCommonIDsMultiplied(IEnumerable<int> ids)
    {
        int firstMostCommon = ids.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
        int secondMostCommon = ids.GroupBy(x => x).OrderByDescending(g => g.Count()).Skip(1).First().Key;
        int thirdMostCommon = ids.GroupBy(x => x).OrderByDescending(g => g.Count()).Skip(2).First().Key;

        return firstMostCommon * secondMostCommon * thirdMostCommon;
    }

    public static int ExtractLeastCommonIDsMultiplied(IEnumerable<int> ids)
    {
        int firstLeastCommon = ids.GroupBy(x => x).OrderBy(g => g.Count()).First().Key;
        int secondLeastCommon = ids.GroupBy(x => x).OrderBy(g => g.Count()).Skip(1).First().Key;
        int thirdLeastCommon = ids.GroupBy(x => x).OrderBy(g => g.Count()).Skip(2).First().Key;
     
        return firstLeastCommon * secondLeastCommon * thirdLeastCommon;
    }
}