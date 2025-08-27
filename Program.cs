using System;
using System.Diagnostics;
using System.Threading;


char[,] map =
{
        { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' },
        { '#','.','.','.','.','.','.','.','#','.','.','.','.','.','.','.','#','.','.','.','#' },
        { '#','.','#','#','#','.','#','.','#','.','#','.','#','.','#','#','#','.','#','.','#' },
        { '#','.','#','.','.','.','#','.','.','.','#','.','.','.','#','.','.','.','#','.','#' },
        { '#','.','#','.','#','#','#','#','#','#','#','#','#','#','#','.','#','.','#','.','#' },
        { '#','.','.','.','#','.','.','.','#','.','.','.','#','.','.','.','#','.','.','.','#' },
        { '#','.','#','#','#','.','#','.','#','#','#','.','#','.','#','#','#','.','#','.','#' },
        { '#','.','#','.','.','.','#','.','.','P','.','.','#','.','.','.','#','.','#','.','#' },
        { '#','.','#','.','#','#','#','#','#','#','#','#','#','#','#','.','#','.','#','.','#' },
        { '#','.','#','.','#','.','.','.','.','.','.','.','.','.','#','.','#','.','#','.','#' },
        { '#','.','#','#','#','.','#','#','#','.','#','.','#','#','#','.','#','#','#','.','#' },
        { '#','.','.','.','.','.','#','.','.','.','#','.','.','.','#','.','.','.','.','.','#' },
        { '#','.','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','.','#' },
        { '#','.','#','.','.','.','.','.','#','.','.','.','.','.','.','.','.','.','#','.','#' },
        { '#','.','#','.','#','#','#','.','#','.','#','#','#','#','#','#','#','.','#','.','#' },
        { '#','.','#','.','#','.','.','.','.','.','.','.','.','.','.','.','#','.','#','.','#' },
        { '#','.','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','.','#' },
        { '#','_','.','.','.','.','.','.','.','.','.','.','.','.','.','.','.','.','.','.','#' },
        { '#','.','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' },
        { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' },
    
};// binary array is used for map
int userPosX = 1, userPosY = 11; // this variballes is responsible for the player's coordinates
// char? action; // this variballe is responsible for the player's movement
int highMap = map.GetLength(0);
int lenMap = map.GetLength(1);
int TimeoutMs = 30;
Console.CursorVisible = false;

void PrintMap()
{
    /*
    this method using double loop processes binary array and prints to console
    */
    for (int i = 0; i! < highMap; i++)
    {
        for (int j = 0; j! < lenMap; j++)
        {
            Console.Write(map[i, j]);
        }
        Console.WriteLine();
    }

}

char GetInput()
    {  
        Stopwatch sw = new Stopwatch();
        sw.Restart();
        char action = ' ';

        while (sw.ElapsedMilliseconds < TimeoutMs)
        {
            if (Console.KeyAvailable)
            {
                action = Console.ReadKey(true).KeyChar; // this variballe is responsible for the player's movement
            if (action == 'a' || action == 'd' || action == 'w' || action == 's')
                    Thread.Sleep(200);
                    return action;
            }
            // Thread.Sleep(50);
        }
        return 'f';
    }

void Moving()
{

    char action = GetInput();
    switch (action)
    {
        case 'w':
            if (map[userPosY - 1, userPosX] != '#')
            {
                userPosY--;
                Console.SetCursorPosition(userPosX, userPosY);
                Console.Write("O");
            }
            break;
        case 's':
            if (map[userPosY + 1, userPosX] != '#')
            {
                userPosY++;
                Console.SetCursorPosition(userPosX, userPosY);
                Console.Write("O");
            }
            break;
        case 'a':
            if (map[userPosY, userPosX - 1] != '#')
            {
                userPosX--;
                Console.SetCursorPosition(userPosX, userPosY);
                Console.Write("O");
            }
            break;
        case 'd':
            if (map[userPosY, userPosX + 1] != '#')
            {
                userPosX++;
                Console.SetCursorPosition(userPosX, userPosY);
                Console.Write("O");

            }
            break;
        default:
            Console.SetCursorPosition(userPosX, userPosY);
            Console.Write("O");

            break;

    }
    Console.SetCursorPosition(0, 0);
    Thread.Sleep(10);


}


void Main()
{
    while (true)
    {


        PrintMap();
        Moving();
        Console.Clear();
        // Console.SetCursorPosition(0, 25);
    }

}
Main();
