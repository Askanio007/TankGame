using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tank.GameLogic
{
    public struct MapData
    {
        public Block[,] Map { get; }
        public Cell PlayerPosition { get; }
        public List<Cell> EnemyPosition { get; }
        public int Height { get; }
        public int Width { get; }

        public MapData(Block[,] map, Cell playerPosition, List<Cell> enemyPosition)
        {
            Map = map;
            PlayerPosition = playerPosition;
            EnemyPosition = enemyPosition;
            Height = map.GetLength(0) * MapGenerator.BLOCK_HEGHT;
            Width = map.GetLength(1) * MapGenerator.BLOCK_WIDTH;
        }
    }
}
