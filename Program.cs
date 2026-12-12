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
            string answer = "1";

            while (answer == "1")
            {
                PlayGame();

                Console.WriteLine("Сыграть ещё раз? 1 - да, 0 - нет");
                answer = Console.ReadLine();
            }

            Console.WriteLine("Игра окончена");
        }

        static void PlayGame()
        {
            ClearBoard();
            currentPlayer = 'X';

            while (true)
            {
                ShowBoard();
                MakeMove();

                if (CheckWin())
                {
                    ShowBoard();
                    Console.WriteLine("Победил игрок " + currentPlayer);
                    return;
                }

                if (CheckDraw())
                {
                    ShowBoard();
                    Console.WriteLine("Ничья");
                    return;
                }

                ChangePlayer();
            }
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

        // проверяет, стоит ли знак текущего игрока во всех трёх клетках
        static bool CheckLine(int a, int b, int c)
        {
            if (board[a] == currentPlayer && board[b] == currentPlayer && board[c] == currentPlayer)
            {
                return true;
            }

            return false;
        }

        static bool CheckWin()
        {
            // горизонтали
            if (CheckLine(0, 1, 2) || CheckLine(3, 4, 5) || CheckLine(6, 7, 8))
            {
                return true;
            }

            // вертикали
            if (CheckLine(0, 3, 6) || CheckLine(1, 4, 7) || CheckLine(2, 5, 8))
            {
                return true;
            }

            // диагонали
            if (CheckLine(0, 4, 8) || CheckLine(2, 4, 6))
            {
                return true;
            }

            return false;
        }

        // если нет ни одной свободной клетки, значит ничья
        static bool CheckDraw()
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[i] != 'X' && board[i] != 'O')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
