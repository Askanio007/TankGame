using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tank.GameLogic
{
    public class MapGenerator
    {
        private static float WATER_PERCENTAGE = 0.2f;
        private static int BLOCK_COUNT_MAP_SIZE = 13;
        public static int BLOCK_WIDTH = 4;
        public static int BLOCK_HEGHT = 2;

        private Random rand = new Random();

        public MapData Generate(int level, int enemyCount)
        {
            Block[,] map = new Block[BLOCK_COUNT_MAP_SIZE, BLOCK_COUNT_MAP_SIZE];
            var labirint = GenerateEllerMaze(map);
            labirint = ReplaceBrickWithWater(labirint);
            List<Block> emptyBlocks = new();

            var length = map.GetLength(0);
            for (int i = 0; i < length; i++)
                for (int j = 0; j < length; j++)
                    if (map[i, j] is EmptyBlock)
                        emptyBlocks.Add(map[i, j]);

            List<Cell> randomItems = emptyBlocks
                .OrderBy(x => rand.Next())
                .Take(enemyCount + 1)
                .Select(x => x.startCell)
                .ToList();
            var playerCell = randomItems[0];
            randomItems.RemoveAt(0);
            return new MapData(map, playerCell, randomItems);
        }

        private Block[,] GenerateEllerMaze(Block[,] maze)
        {
            int height = maze.GetLength(0);
            int width = maze.GetLength(1);

            int rows = height / 2;
            int cols = width / 2;

            for (int i = 0; i < height; i++)
                for (int j = 0; j < width; j++)
                    maze[i, j] = new BrickBlock(new Cell(i * BLOCK_WIDTH, j * BLOCK_HEGHT), null, 2);

            int[] sets = new int[cols];
            int nextSet = 1;

            for (int row = 0; row < rows; row++)
            {
                if (row == 0)
                {
                    for (int col = 0; col < cols; col++)
                        sets[col] = nextSet++;
                }
                else
                {
                    for (int col = 0; col < cols; col++)
                    {
                        int upperCellRow = (row - 1) * 2 + 1;
                        int upperCellCol = col * 2 + 1;

                        if (!(maze[upperCellRow, upperCellCol] is EmptyBlock))
                        {
                            sets[col] = nextSet++;
                        }
                    }
                }

                for (int col = 0; col < cols - 1; col++)
                {
                    bool join = rand.Next(100) < 65;

                    if (sets[col] != sets[col + 1] && join)
                    {
                        int wallRow = row * 2;
                        int wallCol = col * 2 + 1;
                        maze[wallRow, wallCol] = new EmptyBlock(maze[wallRow, wallCol].startCell, null);

                        int oldSet = sets[col + 1];
                        int newSet = sets[col];
                        for (int i = 0; i < cols; i++)
                        {
                            if (sets[i] == oldSet)
                                sets[i] = newSet;
                        }
                    }
                }

                if (row < rows - 1)
                {
                    int[] setCounts = new int[nextSet + 1];
                    for (int col = 0; col < cols; col++)
                    {
                        setCounts[sets[col]]++;
                    }

                    for (int col = 0; col < cols; col++)
                    {
                        bool createPassage = (setCounts[sets[col]] == 1) || (rand.Next(100) < 55);

                        if (createPassage)
                        {
                            int wallRow = row * 2 + 1;
                            int wallCol = col * 2 + 1;
                            maze[wallRow, wallCol] = new EmptyBlock(maze[wallRow, wallCol].startCell, null);
                        }
                    }
                }
            }

            for (int col = 0; col < cols - 1; col++)
            {
                int wallRow = (rows - 1) * 2;
                int wallCol = col * 2 + 1;
                maze[wallRow, wallCol] = new EmptyBlock(maze[wallRow, wallCol].startCell, null);
            }

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    if ((i == 0 && j == 1) || (i == height - 1 && j == width - 2))
                        continue;

                    if (maze[i, j] is BrickBlock && rand.Next(100) < 15)
                    {
                        maze[i, j] = new EmptyBlock(maze[i, j].startCell, null);
                    }
                }
            }

            // пустые пространства
            for (int i = 1; i < height - 2; i++)
            {
                for (int j = 1; j < width - 2; j++)
                {
                    if (rand.Next(100) < 8)
                    {
                        if (maze[i, j] is BrickBlock &&
                            maze[i + 1, j] is BrickBlock &&
                            maze[i, j + 1] is BrickBlock &&
                            maze[i + 1, j + 1] is BrickBlock)
                        {
                            maze[i, j] = new EmptyBlock(maze[i, j].startCell, null);
                            maze[i + 1, j] = new EmptyBlock(maze[i + 1, j].startCell, null);
                            maze[i, j + 1] = new EmptyBlock(maze[i, j + 1].startCell, null);
                            maze[i + 1, j + 1] = new EmptyBlock(maze[i + 1, j + 1].startCell, null);
                        }
                    }
                }
            }

            for (int i = 1; i < height - 1; i++)
            {
                for (int j = 1; j < width - 1; j++)
                {
                    if (maze[i, j] is BrickBlock)
                    {
                        int emptyNeighbors = 0;

                        if (maze[i - 1, j] is EmptyBlock) emptyNeighbors++;
                        if (maze[i + 1, j] is EmptyBlock) emptyNeighbors++;
                        if (maze[i, j - 1] is EmptyBlock) emptyNeighbors++;
                        if (maze[i, j + 1] is EmptyBlock) emptyNeighbors++;

                        if (emptyNeighbors == 4 && rand.Next(100) < 40)
                        {
                            maze[i, j] = new EmptyBlock(maze[i, j].startCell, null);
                        }
                    }
                }
            }
            maze[0, 1] = new EmptyBlock(maze[0, 1].startCell, null);
            maze[height - 1, width - 2] = new EmptyBlock(maze[height - 1, width - 2].startCell, null);

            return maze;
        }

        private Block[,] ReplaceBrickWithWater(Block[,] maze)
        {
            int height = maze.GetLength(0);
            int width = maze.GetLength(0);
            List<(int row, int col)> passages = new List<(int, int)>();

            for (int i = 1; i < height - 1; i++)
            {
                for (int j = 1; j < width - 1; j++)
                {
                    if (maze[i, j] is BrickBlock)
                    {
                        bool isEntrance = (i == 0 && j == 1);
                        bool isExit = (i == height - 1 && j == width - 2);
                        bool isNearEntrance = (i == 1 && j == 1);
                        bool isNearExit = (i == height - 2 && j == width - 2);

                        if (!isEntrance && !isExit && !isNearEntrance && !isNearExit)
                        {
                            passages.Add((i, j));
                        }
                    }
                }
            }
            int blocksToReplace = (int)(passages.Count * WATER_PERCENTAGE);
            blocksToReplace = Math.Max(0, Math.Min(blocksToReplace, passages.Count));
            passages = passages.OrderBy(x => rand.Next()).ToList();
            for (int i = 0; i < blocksToReplace; i++)
            {
                var (row, col) = passages[i];
                maze[row, col] = new WaterBlock(maze[row, col].startCell);
            }

            return maze;
        }



    }
}
