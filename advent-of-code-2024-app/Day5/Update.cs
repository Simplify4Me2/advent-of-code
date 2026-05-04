
namespace advent_of_code_2024_app.Day5
{
    public class Update(int[] pages)
    {
        private int[] _pages = pages;

        public int MiddleNumber => FindMiddleNumber();
        public bool Contains(int page) => _pages.Contains(page);

        public bool IsValid(List<PageOrderingRule> rules)
        {
            if (rules.Count == 0) return true;

            List<int> pageList = [.. _pages];

            foreach (var rule in rules) 
            {
                if (pageList.IndexOf(rule.SecondPageNumber) < pageList.IndexOf(rule.FirstPageNumber))
                    return false;
            }

            return true;
        }

        public Update OrderBy(List<PageOrderingRule> rules)
        {
            List<int> result = [];
            foreach (var page in _pages)
            {
                if (result.Contains(page)) continue;

                foreach (var rule in rules.Where(rule => rule.SecondPageNumber == page)) {
                    if (result.Contains(rule.FirstPageNumber)) continue;

                    result.Add(rule.FirstPageNumber);
                }

                result.Add(page);
            }

            return new([.. result]);

            List<int> pageList = [.. _pages];

            foreach (var rule in rules)
            {
                int firstPageNumberIndex = pageList.IndexOf(rule.FirstPageNumber);
                int secondPageNumberIndex = pageList.IndexOf(rule.SecondPageNumber);

                if (secondPageNumberIndex < firstPageNumberIndex)
                {
                    pageList[firstPageNumberIndex] = rule.SecondPageNumber;
                    pageList[secondPageNumberIndex] = rule.FirstPageNumber;
                }
            }

            _pages = [.. pageList];

            return new(_pages);
        }

        private int FindMiddleNumber()
        {
            int index = _pages.Length / 2;

            return _pages[index];
        }
    }
}
