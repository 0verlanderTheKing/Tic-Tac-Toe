using System;
using System.Windows.Forms;

namespace ASSIGMENT_17
{
    public partial class Form1 : Form
    {
        private const int O = 0;
        private const int X = 1;
        private const int nothing = -1;
        private int wins = 0;
        private int losses = 0;
        private int ties = 0;
        private Random random = new Random();
        private int[,] board = new int[3, 3];

        public Form1()
        {
            InitializeComponent();
            resetGame();
            UpdateStats();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void topLeftLabel_Click(object sender, EventArgs e)
        {
        }

        private void resultLabel_Click(object sender, EventArgs e)
        {
        }
        private Label currentState(int row, int column)
        {
            if (row == 0 && column == 0)
                return topLeftLabel;
            else if (row == 0 && column == 1)
                return topMiddleLabel;
            else if (row == 0 && column == 2)
                return topRightLabel;
            else if (row == 1 && column == 0)
                return middleLeftLabel;
            else if (row == 1 && column == 1)
                return centerLabel;
            else if (row == 1 && column == 2)
                return middleRightLabel;
            else if (row == 2 && column == 0)
                return bottomLeftLabel;
            else if (row == 2 && column == 1)
                return bottomCenterLabel;
            else
                return bottomRightLabel;
        }
        private void resetGame()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    board[row, column] = nothing;
                    currentState(row, column).Text = "";
                }
            }
            resultLabel.Text = "";
        }
        private void PlayGame()
        {
            resetGame();

            int currentPlayer = X;   
            int winner = nothing;

            for (int move = 0; move < 9; move++)
            {
                int row;
                int column;

                do
                {
                    row = random.Next(3);
                    column = random.Next(3);
                }
                while (board[row, column] != nothing);
                board[row, column] = currentPlayer;

                if (currentPlayer == X)
                    currentState(row, column).Text = "X";
                else
                    currentState(row, column).Text = "O";

                if (winner == nothing)
                {
                    int check = CheckWinner();

                    if (check != nothing)
                        winner = check;
                }

                if (currentPlayer == X)
                    currentPlayer = O;
                else
                    currentPlayer = X;
            }
            if (winner == X)
            {
                wins = wins + 1;
                resultLabel.Text = "You Won!";
            }
            else if (winner == O)
            {
                losses = losses + 1;
                resultLabel.Text = "The Computer Won!";
            }
            else
            {
                ties = ties + 1;
                resultLabel.Text = "It was a Tie!";
            }

            UpdateStats();
        }

        private int CheckWinner()
        {
            for (int row = 0; row < 3; row++)
            {
                if (board[row, 0] != nothing && board[row, 0] == board[row, 1] && board[row, 1] == board[row, 2])
                {
                    return board[row, 0];
                }
            }
            for (int column = 0; column < 3; column++)
            {
                if (board[0, column] != nothing && board[0, column] == board[1, column] && board[1, column] == board[2, column])
                {
                    return board[0, column];
                }
            }
            if (board[0, 0] != nothing && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
            {
                return board[0, 0];
            }
            if (board[0, 2] != nothing && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
            {
                return board[0, 2];
            }

            return nothing;
        }

        private void UpdateStats()
        {
            winsLabel.Text = wins.ToString();
            lossesLabel.Text = losses.ToString();
            tiesLabel.Text = ties.ToString();
        }
        private void newGameButton_Click(object sender, EventArgs e)
        {
            PlayGame();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lossesLabel_Click(object sender, EventArgs e)
        {

        }
    }
}