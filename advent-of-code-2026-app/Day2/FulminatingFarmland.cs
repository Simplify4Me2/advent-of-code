namespace advent_of_code_2026_app.Day2;

public class FulminatingFarmland(string waypoints)
{
    public int CalculateTotalDistance(string program)
    {
        int stepCount = 0;

        foreach (var instruction in program)
        {
            stepCount += FindTraveledDistance(instruction, stepCount);
        }

        return stepCount;

        //char programChar = program[0];

        //string waypointsTemp = waypoints;

        //foreach (var color in program)
        //{
        //    try
        //    {
        //        int nextWaypointIndex = waypointsTemp.IndexOf(programChar, stepCount);
        //        stepCount += (nextWaypointIndex - stepCount);
        //    }
        //    catch (ArgumentOutOfRangeException ex)
        //    {
        //        waypointsTemp += waypoints;

        //        int nextWaypointIndex = waypointsTemp.IndexOf(programChar, stepCount);

        //        stepCount += (nextWaypointIndex - stepCount);
        //    }
        //}

        //return stepCount;


        //for (int i = 0; i < program.Length; i++)
        //{
        //    char programChar = program[i];
        //    //int nextWaypointIndex = waypoints.IndexOf(programChar, 0);

        //    //int distanceToNextWaypoint = nextWaypointIndex - i;



        //    for (int j = 0; j < waypoints.Length; j++)
        //    {
        //        stepCount++;
        //        char currentWaypoint = waypoints[j];

        //        if (programChar == currentWaypoint)
        //        {
        //            totalDistance += stepCount;
        //            stepCount = 0;
        //            program = waypoints.Remove(0, i + 1);
        //            break; 
        //        }
        //    }
        //}

        //for (int i = 0; i < waypoints.Length; i++)
        //{
        //    char currentWaypoint = waypointsArray[i];
        //    for (int j = 0; j < program.Length; j++)
        //    {
        //        stepCount++;
        //        if (program[j] == currentWaypoint)
        //        {
        //            totalDistance += stepCount;
        //            stepCount = 0;
        //        }
        //    }
        //}

        //return totalDistance;
    }

    public int FindTraveledDistance(char instruction, int stepCount)
    {
        int distance = waypoints.IndexOf(instruction, stepCount) - stepCount;

        if (distance <= 0)
        {
            stepCount++;
            distance = waypoints.IndexOf(instruction, stepCount) - stepCount;
            distance++;
        }

        return distance;
    }

    public string ReadProgram()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Day2", "program.txt");

        return File.ReadAllText(path);
    }
}
