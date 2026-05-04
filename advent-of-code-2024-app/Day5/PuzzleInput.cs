
namespace advent_of_code_2024_app.Day5
{
    public class PuzzleInput(List<PageOrderingRule> rules, List<Update> updates)
    {
        public List<Update> ValidUpdates => updates.Where(update => update.IsValid(FindApplicableRules(update))).ToList();
        public List<Update> InvalidUpdates => updates.Where(update => !update.IsValid(FindApplicableRules(update))).ToList();

        public static int CalculateSum(List<Update> updates) => updates.Sum(update => update.MiddleNumber);

        private List<PageOrderingRule> FindApplicableRules(Update update) => rules.Where(rule => update.Contains(rule.FirstPageNumber) && update.Contains(rule.SecondPageNumber)).ToList();
    }
}
