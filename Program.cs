using System;

namespace TicTacToe
{
    class Program
    {
        // игровое поле, 9 клеток
        static char[] board = new char[9];
        // игрок, который сейчас ходит
        static char currentPlayer = 'X';

        static void Main(string[] args)
        {
            PlayGame();
        }

        static void PlayGame()
        {
            ClearBoard();

            for (int move = 0; move < 9; move++)
            {
                ShowBoard();
                MakeMove();

                ChangePlayer();
            }

            ShowBoard();
        }

        // в пустых клетках стоят их номера, чтобы было понятно куда ходить
        static void ClearBoard()
        {
            board = new char[] { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        }

        static void ShowBoard()
        {
            Console.WriteLine();
            Console.WriteLine(" " + board[0] + " | " + board[1] + " | " + board[2]);
            Console.WriteLine("---+---+---");
            Console.WriteLine(" " + board[3] + " | " + board[4] + " | " + board[5]);
            Console.WriteLine("---+---+---");
            Console.WriteLine(" " + board[6] + " | " + board[7] + " | " + board[8]);
            Console.WriteLine();
        }

        static void MakeMove()
        {
            int cell = 0;
            bool correct = false;

            while (correct == false)
            {
                Console.Write("Ходит игрок " + currentPlayer + ". Введите номер клетки (1-9): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out cell) == false)
                {
                    Console.WriteLine("Нужно ввести число!");
                }
                else if (cell < 1 || cell > 9)
                {
                    Console.WriteLine("Число должно быть от 1 до 9!");
                }
                else if (board[cell - 1] == 'X' || board[cell - 1] == 'O')
                {
                    Console.WriteLine("Эта клетка уже занята!");
                }
                else
                {
                    correct = true;
                }
            }

            board[cell - 1] = currentPlayer;
        }

        static void ChangePlayer()
        {
            if (currentPlayer == 'X')
            {
                currentPlayer = 'O';
            }
            else
            {
                currentPlayer = 'X';
            }
        }
    }
}
