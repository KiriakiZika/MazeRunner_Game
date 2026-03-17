using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Ink;

namespace MazeRunner.UI
{
    public class Maze
    {
        const int stRows = 3;
        const int stColumns = 4;

        private Grid parent;
        private Cell[,] board;
        public List<Cell> border = new List<Cell>();

        public Cell snake;
        public Cell reward;

        public Maze(Grid parent)
        {
            this.parent = parent;
        }

        //multiplier makes grid bigger/smaller
        public void CreateEmptyGrid(int multiplier)
        {
            parent.Children.Clear();
            parent.RowDefinitions.Clear();
            parent.ColumnDefinitions.Clear();

            int rows = stRows * multiplier;
            int columns = stColumns * multiplier;
            board = new Cell[rows, columns];

            // Create rows (Y)
            for (int y = 0; y < rows; y++)
            {
                parent.RowDefinitions.Add(new RowDefinition());
            }

            // Create columns (X)
            for (int x = 0; x < columns; x++)
            {
                parent.ColumnDefinitions.Add(new ColumnDefinition());
            }

            // Create cells
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    var cell = new Cell(y, x, this);
                    if (x==0 || y==0 || x==columns-1 || y==rows-1)
                    {
                        cell.setToBorder();
                        border.Add(cell);
                    }
                    else
                    {
                        cell.setToPath();
                    }

                    Grid.SetRow(cell.UiElement, y);
                    Grid.SetColumn(cell.UiElement, x);

                    parent.Children.Add(cell.UiElement);
                    board[y, x] = cell;
                }
            }
            board[1,1].setToSnake();
            snake = board[1, 1];

            board[rows - 2, columns - 2].setToReward();
            reward = board[rows - 2, columns - 2];
        }

        public void CreateRandomGrid(int multiplier)
        {
            CreateEmptyGrid(multiplier);
            Random rand = new Random();
            for (int y = 1; y < board.GetLength(0) - 1; y++)
            {
                for (int x = 1; x < board.GetLength(1) - 1; x++)
                {
                    if (rand.NextDouble() < 0.3) // 30% chance to be a border
                    {
                        board[y, x].setToBorder();
                    }
                }
            }
        }
    }
}
