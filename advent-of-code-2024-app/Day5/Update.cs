namespace advent_of_code_2024_app.Day5
{
    public class Update(int[] pages)
    {
        public int MiddleNumber => FindMiddleNumber();

        public bool Contains(int page)
        { 
            return pages.Contains(page);
        }

        public bool IsValid(List<PageOrderingRule> applicableRules)
        {
            if (applicableRules.Count == 0) return true;

            List<int> pageList = pages.ToList();

            foreach (var rule in applicableRules) 
            {
                if (pageList.IndexOf(rule.SecondPageNumber) < pageList.IndexOf(rule.FirstPageNumber))
                    return false;
            }

            return true;
        }

        private int FindMiddleNumber()
        {
            int index = pages.Length / 2;

            return pages[index];
        }
    }
}
