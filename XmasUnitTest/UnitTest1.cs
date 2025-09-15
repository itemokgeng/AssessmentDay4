using Core.Interface;
using Core.Models;
using ServiceLogic;

namespace XmasUnitTest
{
    public class UnitTest1
    {
        [Fact]
        public void TestWordXmasCount()
        {
            char[][] grid =
            [
                    "MSAMXMSMSA".ToCharArray(),
                    "AMXSXMAAMM".ToCharArray(),
                    "MXMXAXMASX".ToCharArray(),
                    "XMASAMXAMM".ToCharArray(),
                    "XXAMMXXAMA".ToCharArray(),   
                    "SMSMSASXSS".ToCharArray(),
                    "SAXAMASAAA".ToCharArray(),
                    "MAMMMXMMMM".ToCharArray(),
                    "MSAMASMSMX".ToCharArray(),
                    "MMMSXXMASM".ToCharArray()
            ];

            var wordSearch = new Grid(grid);
            ISearcher searcher = new XmasSearch();

            int wordCount = searcher.CountWord(wordSearch);
            Assert.Equal(11,wordCount);
        }
    }
}