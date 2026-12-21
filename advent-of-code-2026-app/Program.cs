using advent_of_code_2026_app.Day2;

const string waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";

var fulminatingFarmland = new FulminatingFarmland(waypoints);
string program = fulminatingFarmland.ReadProgram();

int result = fulminatingFarmland.CalculateTotalDistance(program);

Console.WriteLine($"The result is: {result}");
