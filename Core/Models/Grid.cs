using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Grid
    {
        public char[][] TwoD { get; }
        public int Rows => TwoD.Length;
        public int Columns => TwoD[0].Length;


        public Grid(char[][] cells)
        {
            if (cells == null || cells.Length == 0 || cells.Any(row => row.Length != cells[0].Length))
                throw new ArgumentException("Invalid grid layout");
            TwoD = cells;
        }

        public bool IsChecked(int row, int column)
        {
            return row >= 0 && row < Rows && column >= 0 && column < Columns;
        }
        
        public char Cells(int row, int column)
        {
            return TwoD[row][column];
        }
        
    }
}
