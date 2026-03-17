using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace MazeRunner
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly UI.Maze m;

        private int iterationSpeed = 500; // milliseconds
        bool acceptingUserInput = true;
        bool continuePlaying;

        public MainWindow()
        {
            InitializeComponent();

            m = new UI.Maze(GameGrid);
            m.CreateEmptyGrid(3);
        }


        //player buttons
        private async void PlayBtnClick(object sender, RoutedEventArgs e)
        {
            if (continuePlaying)
            {
                acceptingUserInput = false;
                continuePlaying = false;
                playPauseBtn.Content = "PLAY";
            }
            else
            {
                acceptingUserInput = false;
                continuePlaying = true;
                playPauseBtn.Content = "PAUSE";
                while (continuePlaying)
                {
                    NextBtnClick(sender, e);
                    await Task.Delay(iterationSpeed);
                }
            }
        }
        private void NextBtnClick(object sender, RoutedEventArgs e)
        {
            acceptingUserInput = false;

           //LOGIC

        }
        private void ResetBtnClick(object sender, RoutedEventArgs e)
        {
            acceptingUserInput = true;
            continuePlaying = false;
            playPauseBtn.Content = "PLAY";
            m.CreateEmptyGrid((int)GridSlider.Value);
        }


        //EVENT LISTENERS - MODIFICATIONS
        private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            iterationSpeed = (int)e.NewValue;
            speedTxtlock.Text = $"Speed: {iterationSpeed} ms";
        }

        private void GridSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (GameGrid == null)
                return;
            gridMult.Text = $"Grid Size: {(int)e.NewValue}";
            m.CreateEmptyGrid((int)e.NewValue);
        }

        private void ShowRuleset_BtnClick(object sender, RoutedEventArgs e)
        {
            string text = @"RULESET:

    The purple square is a snake.
    The snake wants to get to the green square.
    You can change the location of the green square with right click.

    The snake can move up,down,left and right, not in diagonals.
    The snake can only move in white squares.
    The snake cannot go on top of or pass a black square.
    You can change the squares by left click to be either white or black interchangeably.
";
            MessageBox.Show(text);
        }
    }
}
