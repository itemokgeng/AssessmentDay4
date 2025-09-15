using Core.Interface;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLogic
{
    public class XmasSearch : ISearcher
    {
        public static readonly (int directionX, int directionY)[] Directions =
        [
            (0, 1),
            (1, 0),
            (1, 1),
            (1, -1),
            (0, -1),
            (-1, 0),
            (-1, -1),
            (-1, 1)
        ];

        public int CountWord(Grid grid)
        {
            int count = 0;
            string mainWord = "XMAS";

            for (int row = 0; row < grid.Rows; row++)
            {
                for (int column = 0; column < grid.Columns; column++)
                {
                    foreach (var (directionX, directionY) in Directions)
                    {
                        if (IsFound(grid, row, column, directionX, directionY, mainWord))
                        {
                            count++;
                        }
                    }
                }
            }
            return count;

        }
        //ckecking the word in the grid if its found or not
        // check starting from (row, column) in the direction (directionX, directionY)
        public bool IsFound(Grid grid, int row, int column, int directionX, int directionY, string mainWord)
        {
            for (int i = 0; i < mainWord.Length; i++)
            {
                int newRow = row + directionX * i;
                int newColumn = column + directionY * i;

                if (!grid.IsChecked(newRow, newColumn) || grid.Cells(newRow, newColumn) != mainWord[i])
                {
                    return false;
                }
            }
            return true;
        }

        public int WordCenter(Grid grid)
        {
            int toralWord = 0;
            var directions = new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) };

            for (int row = 1; row < grid.Rows - 1; row++)
            {
                for (int column = 1; column < grid.Columns - 1; column++)
                {
                    if (grid.Cells(row, column) != 'A') continue;
                    {
                        int mCount = 0;
                        int sCount = 0;

                        foreach (var (directionX, directionY) in directions)
                        {
                            int newRow = row + directionX;
                            int newColumn = column + directionY;

                            if (grid.IsChecked(newRow, newColumn))
                            {
                                char ch = grid.Cells(row, column);
                                if (ch == 'M') mCount++;
                                if (ch == 'S') sCount++;
                            }
                            if (mCount == 2 && sCount == 2)
                            {
                                toralWord++;
                            }
                        }
                    }
                }
            }
            return toralWord;
        }
    }
}
