using advent_of_code_2024_app.Day5;

namespace advent_of_code_2024_tests.Day5
{
    public class UpdateTest
    {
        [Fact]
        public void IsValid()
        {
            Update update = new([75, 47, 61, 53, 29]);

            PageOrderingRule rule1 = new(75, 47);
            PageOrderingRule rule2 = new(75, 61);
            PageOrderingRule rule3 = new(75, 53);
            PageOrderingRule rule4 = new(75, 29);
            
            PageOrderingRule rule5 = new(47, 61);
            PageOrderingRule rule6 = new(47, 53);
            PageOrderingRule rule7 = new(47, 29);
            
            PageOrderingRule rule8 = new(61, 53);
            PageOrderingRule rule9 = new(61, 29);
            
            PageOrderingRule rule10 = new(53, 29);

            bool result = update.IsValid([rule1, rule2, rule3, rule4, rule5, rule6, rule7, rule8, rule9, rule10]);

            Assert.True(result);
        }

        [Fact]
        public void IsInvalid()
        {
            Update update = new([61, 13, 29]);

            PageOrderingRule rule = new(29, 13);

            bool result = update.IsValid([rule]);

            Assert.False(result);
        }

        [Fact]
        public void OrderBy()
        {
            Update update = new([61, 13, 29]);

            PageOrderingRule rule = new(29, 13);

            var orderedUpdate = update.OrderBy([rule]);

            Assert.Equal(29, orderedUpdate.MiddleNumber);
        }

        [Fact]
        public void OrderBy_TwoRules()
        {
            Update update = new([61, 13, 29]);

            PageOrderingRule firstRule = new(29, 13);
            PageOrderingRule secondRule = new(29, 61);

            var orderedUpdate = update.OrderBy([firstRule, secondRule]);

            Assert.Equal(61, orderedUpdate.MiddleNumber);
        }

        [Fact]
        public void OrderByMultipleRules()
        {
            Update update = new([97, 13, 75, 29, 47]);

            PageOrderingRule rule1 = new(97, 13);
            PageOrderingRule rule2 = new(97, 61);
            PageOrderingRule rule3 = new(97, 47);
            PageOrderingRule rule4 = new(97, 29);
            PageOrderingRule rule5 = new(97, 53);
            PageOrderingRule rule6 = new(97, 75);

            PageOrderingRule rule7 = new(75, 29);
            PageOrderingRule rule8 = new(75, 53);
            PageOrderingRule rule9 = new(75, 47);
            PageOrderingRule rule10 = new(75, 61);
            PageOrderingRule rule11 = new(75, 13);

            PageOrderingRule rule12 = new(29, 13);
            
            PageOrderingRule rule13 = new(47, 53);
            PageOrderingRule rule14 = new(47, 13);
            PageOrderingRule rule15 = new(47, 61);
            PageOrderingRule rule16 = new(47, 29);

            var orderedUpdate = update.OrderBy([rule1, rule2, rule3, rule4, rule5, rule6, rule7, rule8, 
                rule9, rule10, rule11, rule12, rule13, rule14, rule15, rule16]);

            Assert.Equal(47, orderedUpdate.MiddleNumber);
        }
    }
}
