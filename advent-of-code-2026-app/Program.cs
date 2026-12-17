using advent_of_code_2026_app.Day2;

var fulminatingFarmland = new FulminatingFarmland("roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv");
string program = fulminatingFarmland.ReadProgram();

int result = fulminatingFarmland.CalculateDistance(program);

Console.WriteLine($"The result is: {result}");
