using advent_of_code_2026_app.Day2;

const string waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";

var fulminatingFarmland = new FulminatingFarmland(waypoints);
string program = fulminatingFarmland.ReadProgram();

string rearrangedProgram = fulminatingFarmland.RearrangeColors(program);

int result = fulminatingFarmland.CalculateTotalDistance(rearrangedProgram);

Console.WriteLine($"The result is: {result}");
