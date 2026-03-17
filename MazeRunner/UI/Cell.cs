using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MazeRunner
{
    enum CellState
    {
        Path,
        Border,
        Reward,
        Snake
    }

    public class Cell
    {
        UI.Maze gridParent;
        public int X { get; }
        public int Y { get; }
        CellState state;
        public Border UiElement { get; set; }

        public Cell(int row, int column, UI.Maze gridParent)
        {
            X = row;
            Y = column;
            this.gridParent = gridParent;

            UiElement = new Border
            {
                BorderThickness = new Thickness(0.5),
                CornerRadius = new CornerRadius(2)
            };

            UiElement.MouseLeftButtonDown += UiElement_LeftClick;
            UiElement.MouseRightButtonDown += UiElement_RightClick;
        }

        public void setToPath()
        {
            state = CellState.Path;
            UiElement.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFC6D2E1");
            UiElement.BorderBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFC6D2E1");
        }

        public void setToBorder()
        {
            state = CellState.Border;
            UiElement.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF222625");
            UiElement.BorderBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF000000");
        }

        public void setToReward()
        {
            state = CellState.Reward;
            UiElement.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFB9F2B9");
            UiElement.BorderBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFB9F2B9");
        }

        public void setToSnake()
        {
            state = CellState.Snake;
            UiElement.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#896CD9");
            UiElement.BorderBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#896CD9");
        }

        private void UiElement_LeftClick(object sender, MouseButtonEventArgs e)
        {
            if (state == CellState.Snake || state == CellState.Reward || gridParent.border.Contains(this)) 
            {
                return;
            }
            
            if (state == CellState.Border)
                setToPath();
            else
                setToBorder();
        }

        private void UiElement_RightClick(object sender, MouseButtonEventArgs e)
        {
            if (state == CellState.Snake || gridParent.border.Contains(this))
            {
                return;
            }
            //discard old reward
            gridParent.reward.setToPath();

            //make new (only one at a time)
            setToReward();
            gridParent.reward = this;
        }
    }
}
