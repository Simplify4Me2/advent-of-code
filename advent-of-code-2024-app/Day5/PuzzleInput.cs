
namespace advent_of_code_2024_app.Day5
{
    public class PuzzleInput(List<PageOrderingRule> rules, List<Update> updates)
    {
        public int SumOfCorrectlyOrderedUpdates => CalculateSum();
        public int SumOfIncorrectlyOrderedUpdates => OrderAndCalculateSum();


        private int CalculateSum()
        {
            int sum = 0;

            foreach (Update update in updates) 
            {
                List<PageOrderingRule> applicableRules = FindApplicableRules(update);
                if (update.IsValid(applicableRules))
                    sum += update.MiddleNumber;
            }

            return sum;
        }

        private List<PageOrderingRule> FindApplicableRules(Update update)
        {
            return rules.Where(rule => update.Contains(rule.FirstPageNumber) && update.Contains(rule.SecondPageNumber)).ToList();
        }

        public int OrderAndCalculateSum()
        {
            return CalculateSum();
        }
    }
}
