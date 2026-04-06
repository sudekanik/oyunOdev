using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace SkorToplamaOyunu
{
    class Program

    {
        
        static int width = 40; 
        static int height = 20; 
        static int playerX = width / 2; 
        static int playerY = height - 1; 
        static int score = 0;
        static int targetScore = 15; 
        static bool isGameRunning = true;

        
        static string logFile = "game_log.txt";

        
        class FallingObject
        {
            public int X { get; set; }
            public int Y { get; set; }
        }

        static List<FallingObject> objects = new List<FallingObject>();
        static Random rand = new Random();

        static void Main(string[] args)
        {
          
            Console.CursorVisible = false;

            
            File.WriteAllText(logFile, "--- OYUN BAŞLADI ---\n");
            Log("Sistem -> Oyun başlatıldı, değişkenler yüklendi.");

            int frameCount = 0; 

           
            while (isGameRunning)
            {
                
                
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                   
                    Log($"INPUT -> key={keyInfo.Key} playerX={playerX} playerY={playerY}");

                   
                    Console.SetCursorPosition(playerX, playerY);
                    Console.Write(" ");

                   
                    if (keyInfo.Key == ConsoleKey.LeftArrow && playerX > 0) playerX--;
                    if (keyInfo.Key == ConsoleKey.RightArrow && playerX < width - 1) playerX++;
                }

              
                frameCount++;
               
                if (frameCount % 4 == 0)
                {
                    
                    if (rand.Next(0, 100) < 30)
                    {
                        int spawnX = rand.Next(0, width);
                        objects.Add(new FallingObject { X = spawnX, Y = 0 });
                        Log($"UPDATE -> itemSpawned x={spawnX} y=0");
                    }

                    
                    for (int i = objects.Count - 1; i >= 0; i--)
                    {
                      
                        Console.SetCursorPosition(objects[i].X, objects[i].Y);
                        Console.Write(" ");

                        objects[i].Y++; 

                        
                        Log($"UPDATE -> itemMoved x={objects[i].X} y={objects[i].Y}");

                        
                        if (objects[i].X == playerX && objects[i].Y == playerY)
                        {
                            score++; 
                            Log($"COLLISION -> score={score}"); 
                            objects.RemoveAt(i); 
                            continue;
                        }

                        
                        if (objects[i].Y >= height)
                        {
                            objects.RemoveAt(i);
                        }
                    }
                }

                Console.SetCursorPosition(0, 0);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"Skor: {score} / {targetScore}");
                Console.ResetColor();

                
                Console.ForegroundColor = ConsoleColor.Cyan;
                foreach (var obj in objects)
                {
                    Console.SetCursorPosition(obj.X, obj.Y);
                    Console.Write("O");
                }
                Console.ResetColor();

                Console.SetCursorPosition(playerX, playerY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("@");
                Console.ResetColor();

               
                if (score >= targetScore)
                {
                    isGameRunning = false;
                    Log($"GAME OVER -> Hedef skora ulaşıldı. Final Score: {score}"); 
                }

                Thread.Sleep(20);
            }

            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("Tebrikler, Oyunu Kazandınız!");
            Console.WriteLine($"Final Skorunuz: {score}");
            Console.WriteLine("=================================");
            Console.WriteLine($"\nLog dosyası kaydedildi: {Path.GetFullPath(logFile)}");
            Console.ReadLine(); 
        }

       
        static void Log(string message)
        {
            try
            {
                
                string time = DateTime.Now.ToString("HH:mm:ss.fff");
                
                File.AppendAllText(logFile, $"[{time}] {message}\n");
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}
