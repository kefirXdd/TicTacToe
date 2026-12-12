using System;

class Program
{
    static char[] board = new char[9];
    static char player = 'X';

    static void Main()
    {
        Game();
    }

    static void Game()
    {
        board = "123456789".ToCharArray();

        for (int move = 0; move < 9; move++)
        {
            Print();
            board[ReadMove()] = player;
            player = player == 'X' ? 'O' : 'X';
        }
        Print();
    }

    static void Print()
    {
        for (int i = 0; i < 9; i += 3)
            Console.WriteLine(board[i] + " " + board[i + 1] + " " + board[i + 2]);
    }

    // спрашиваем, пока не введут свободную клетку от 1 до 9
    static int ReadMove()
    {
        while (true)
        {
            Console.Write("Ходит " + player + ", введите клетку 1-9: ");
            int n;
            if (int.TryParse(Console.ReadLine(), out n) && n >= 1 && n <= 9
                && board[n - 1] != 'X' && board[n - 1] != 'O')
                return n - 1;
            Console.WriteLine("Неверный ввод или клетка занята");
        }
    }
}
