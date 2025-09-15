
using Core.Interface;
using Core.Models;
using ServiceLogic;
try
{
    Grid grid = FileReader.ReadingFile("Xmas.txt");
    ISearcher searcher = new XmasSearch();

    int countWord = searcher.CountWord(grid);
    int wordCenter = searcher.WordCenter(grid);

    Console.WriteLine($"Word Count: {countWord}");
    Console.WriteLine($"Word Center: {wordCenter}");
    Console.ReadLine();

}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}