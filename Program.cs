using System;

class Program
{
    static char[] board = new char[9];
    static char player = 'X';

    static void Main()
    {
        while (true)
        {
            Game();
            Console.Write("Новая игра? (1 - да, 0 - выход): ");
            if (Console.ReadLine() != "1")
                break;
        }
    }

    static void Game()
    {
        player = 'X';
        board = "123456789".ToCharArray();

        while (true)
        {
            Print();
            board[ReadMove()] = player;
            if (IsWin()) { Print(); Console.WriteLine("Победил " + player); return; }
            if (IsDraw()) { Print(); Console.WriteLine("Ничья"); return; }
            player = player == 'X' ? 'O' : 'X';
        }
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

    static bool IsWin()
    {
        int[,] lines = { {0,1,2}, {3,4,5}, {6,7,8}, {0,3,6}, {1,4,7}, {2,5,8}, {0,4,8}, {2,4,6} };
        for (int i = 0; i < 8; i++)
            if (board[lines[i, 0]] == player && board[lines[i, 1]] == player && board[lines[i, 2]] == player)
                return true;
        return false;
    }

    static bool IsDraw()
    {
        foreach (char c in board)
            if (c != 'X' && c != 'O')
                return false;
        return true;
    }
}
