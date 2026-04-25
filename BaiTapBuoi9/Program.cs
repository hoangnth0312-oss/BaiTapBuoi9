using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        int[,] map = new int[10, 10];
        Random rand = new Random();
        int playerX = 0; 
        int playerY = 0;
        
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                map[i, j] = rand.Next(0, 3);
            }
        }
        map[0, 0] = 0;
        
        while (true)
        {
            Console.Clear();

            Console.WriteLine("Giấu tiền");
            
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == playerX && j == playerY)
                    {
                        Console.Write("👱 ");
                    }
                    else
                    {
                        switch (map[i, j])
                        {
                            case 0: Console.Write("🟫 "); break; 
                            case 1: Console.Write("📦 "); break;
                            case 2: Console.Write("💰 "); break;
                        }
                    }
                }
                Console.WriteLine();
            }

            // 5. Nhận Input
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            char key = char.ToLower(keyInfo.KeyChar);
            
            if (key == 'q') break;
            
            switch (key)
            {
                case 'w': // Lên
                    if (playerX > 0 && map[playerX - 1, playerY] == 0) 
                        playerX--;
                    break;
                case 's': // Xuống
                    if (playerX < 9 && map[playerX + 1, playerY] == 0) 
                        playerX++;
                    break;
                case 'a': // Trái
                    if (playerY > 0 && map[playerX, playerY - 1] == 0) 
                        playerY--;
                    break;
                case 'd': // Phải
                    if (playerY < 9 && map[playerX, playerY + 1] == 0) 
                        playerY++;
                    break;
            }
        }
    }
}
