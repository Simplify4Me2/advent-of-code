namespace advent_of_code_2026_app.Day2;

public class FulminatingFarmland(string waypoints)
{
    public static string[] WaypointsToArray(string waypoints)
    {
        var result = new string[48];
        for (int i = 0; i < 48; i++)
        {
            result[i] = waypoints.Substring(i, 1);
        }
        return result;
    }

    public int CalculateDistance(string program)
    {
        throw new NotImplementedException();
    }

    public string ReadProgram()
    {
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

        return string.Empty;
    }
}
