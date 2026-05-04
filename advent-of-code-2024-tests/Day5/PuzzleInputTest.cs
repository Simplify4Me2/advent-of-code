using advent_of_code_2024_app.Day5;

namespace advent_of_code_2024_tests.Day5
{
    public class PuzzleInputTest
    {
        [Fact]
        public void Sum_SingleRule_SingleUpdate_ReturnsMiddleNumber()
        {
            PageOrderingRule rule = new(47, 53);
            Update update = new([75, 47, 61, 53, 29]);

            PuzzleInput input = new([rule], [update]);



            Assert.Equal(61, input.ValidUpdates.Sum(update => update.MiddleNumber));
        }
    }
}
