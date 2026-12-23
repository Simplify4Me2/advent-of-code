using advent_of_code_2026_app.Day3;

var path = Path.Combine(AppContext.BaseDirectory, "Day3", "puzzle-input.txt");

var map = FoggyForest.ReadMapFromFile(path);

int result = FoggyForest.CountSquareFormations(map);

Console.WriteLine($"The result is: {result}");
