namespace advent_of_code_2024_app.Day5
{
    public static class PrintQueue
    {
        public static void Run()
        {
            string? line;
            try
            {
                StreamReader sr = new("D:\\Git\\advent-of-code\\advent-of-code-2024-app\\Day5\\input-print-queue.txt");
                line = sr.ReadLine();
                List<PageOrderingRule> rules = [];
                List<Update> updates = [];

                while (line != null)
                {
                    Console.WriteLine(line);
                    if (line == string.Empty) line = sr.ReadLine();

                    if (line?.Length == 5)
                    {
                        string[] ruleNumbers = line.Split('|');
                        if (int.TryParse(ruleNumbers.First(), out int firstRuleNumber) &&
                            int.TryParse(ruleNumbers.Last(), out int secondRuleNumber))
                        {

                            PageOrderingRule rule = new(firstRuleNumber, secondRuleNumber);
                            rules.Add(rule);
                        }
                    }
                    else
                    {
                        string[] pageNumbers = line?.Split(',') ?? [];
                        int[] pages = new int[pageNumbers.Length];

                        for (int i = 0; i < pageNumbers.Length; i++)
                        {
                            if (int.TryParse(pageNumbers[i], out int pageNumber))
                                pages[i] = pageNumber;
                        }
                        updates.Add(new(pages));
                    }

                    line = sr.ReadLine();
                }

                sr.Close();

                PuzzleInput input = new(rules, updates);

                //int result = input.ValidUpdates.Sum(update => update.MiddleNumber);
                //Console.WriteLine($"The sum of the middle page number from the correctly-ordered updates is: {result}");

                int result = input.InvalidUpdates.Select(update => update.OrderBy(rules)).Sum(update => update.MiddleNumber);
                Console.WriteLine($"The sum of the middle page number from the incorrectly-ordered updates is: {result}");


                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception: {e.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Executing final block.");
            }
        }
    }
}

