
using System.Reflection;
using Tank.GameLogic;
using Tank.Input;
using Tank.Render;

namespace Tank
{
    internal class TankGame
    {
        public static void Main(string[] args)
        {
            MapGenerator mapGenerator = new MapGenerator();
            var levelNumber = 1;
            var mapData = mapGenerator.Generate(levelNumber, 2);
            var input = new ConsoleInput();

            var renderer = new ConsoleRenderer(mapData.Map);
            var gameLogic = new TankGameLogic(input, renderer, mapData.PlayerPosition, mapData.EnemyPosition);
            var lastFrameTime = DateTime.Now;
            bool levelInProgress = false;

            int windowWidth = mapData.Width / 2;
            int windowHeight = mapData.Height / 2;
            while (true)
            {
                if (!levelInProgress)
                {
                    PrintText(windowWidth, windowHeight, $"Level {levelNumber}");
                    var key = Console.ReadKey(true);
                    while(ConsoleKey.Enter != key.Key)
                    {
                        key = Console.ReadKey(true);
                    }
                    levelInProgress = true;
                    Console.Clear();
                    Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop);    
                }


                var frameStartTime = DateTime.Now;
                float deltaTime = (float)(frameStartTime - lastFrameTime).TotalSeconds;
                gameLogic.Update(deltaTime);
                
                lastFrameTime = frameStartTime;
                input.Update();
                renderer.Render();

                if (gameLogic.PlayerLose)
                {
                    Console.Clear();
                    levelInProgress = false;
                    PrintText(windowWidth, windowHeight, "Game over! Press any key to Restart or Q for Exit");
                    var key = Console.ReadKey(true);
                    if (ConsoleKey.Q != key.Key)
                    {
                        mapData = mapGenerator.Generate(levelNumber, 2);
                        renderer = new ConsoleRenderer(mapData.Map);
                        gameLogic = new TankGameLogic(input, renderer, mapData.PlayerPosition, mapData.EnemyPosition);
                        Console.Clear();
                    }
                    else
                    {
                        Environment.Exit(0);
                    }
                }
                if (gameLogic.GameFinish)
                {
                    Console.Clear();
                    levelInProgress = false;
                    levelNumber = levelNumber + 1;
                    mapData = mapGenerator.Generate(levelNumber, 2);
                    renderer = new ConsoleRenderer(mapData.Map);
                    gameLogic = new TankGameLogic(input, renderer, mapData.PlayerPosition, mapData.EnemyPosition);
                }
            }
        }

        private static void PrintText(int windowWidth, int windowHeight, string text)
        {
            Console.SetCursorPosition(windowWidth, windowHeight);
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(text);
        }

    }
}