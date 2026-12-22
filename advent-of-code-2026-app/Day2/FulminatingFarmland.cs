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

        char currentColor = 'r';

        while (program.Length > 0)
        {
            char nextColor = FindNextFurthestInstruction(currentColor, program);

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

    public char FindNextFurthestInstruction(char currentColor, string program)
    {
        if (program.Contains(currentColor))
            return currentColor;

        string recurringSequence = "roygbv";
        char furthestColor = currentColor;

        while (!program.Contains(furthestColor))
        {
            int currentIndex = recurringSequence.IndexOf(furthestColor);
            if (currentIndex == 0)
                furthestColor = recurringSequence[recurringSequence.Length - 1];
            else
                furthestColor = recurringSequence[currentIndex - 1];
        }

        return furthestColor;
    }
}
