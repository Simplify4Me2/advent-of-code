namespace advent_of_code_2026_app.Day2;

public class FulminatingFarmland
{
    private string _waypoints { get; set; }

    public FulminatingFarmland(string waypoints)
    {
        _waypoints = waypoints;
    }

    public int CalculateTotalDistance(string program)
    {
        int stepCount = 0;

        foreach (var instruction in program)
        {
            stepCount += FindTraveledDistance(instruction, stepCount);
        }

        return stepCount;
    }

    public int FindTraveledDistance(char instruction, int stepCount)
    {
        if (stepCount >= _waypoints.Length - 6)
            _waypoints = _waypoints + _waypoints;

        int distance = _waypoints.IndexOf(instruction, stepCount) - stepCount;

        if (distance <= 0)
        {
            stepCount++;
            distance = _waypoints.IndexOf(instruction, stepCount) - stepCount;
            distance++;
        }

        return distance;
    }

    public string ReadProgram()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Day2", "program.txt");

        return File.ReadAllText(path);
    }

    public string RearrangeColors(string program)
    {
        string result = string.Empty;

        var redColors = program.Where(c => c == 'r');

        foreach (var instruction in redColors)
        {
            result += instruction;
        }

        char currentColor = 'r';

        //var orangeColors = program.Where(c => c == 'o');
        //var yellowColors = program.Where(c => c == 'y');
        //var greenColors = program.Where(c => c == 'g');
        //var blueColors = program.Where(c => c == 'b');
        //var violetColors = program.Where(c => c == 'v');

        while (program.Length > 0)
        {
            char nextColor = FindNextBestColor(currentColor, program);

            if (nextColor.ToString() != string.Empty)
            {

                foreach (var color in program.Where(color => color == nextColor))
                {
                    result += color;
                }

                program = program.Replace(nextColor.ToString(), string.Empty);
            }
        }

        return result;
    }

    public char FindNextBestColor(char currentColor, string program)
    {
        string recurringSequence = "roygbv";

        if (program.Contains(currentColor))
            return currentColor;

        return recurringSequence[(recurringSequence.IndexOf(currentColor) + 1) % recurringSequence.Length];
    }
}
