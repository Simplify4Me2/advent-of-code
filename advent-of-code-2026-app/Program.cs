using advent_of_code_2026_app.Day1;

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

int result = DustyShed.ExctractLeastCommonIDsMultiplied(input);

Console.WriteLine($"The result is: {result}");
