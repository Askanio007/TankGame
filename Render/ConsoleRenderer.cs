using Tank.GamePlay;

namespace Tank.Render
{
    class ConsoleRenderer
    {
        private Dictionary <Cell, Block> _blocks;
        private List<Cell> _emptyBlocks = new List<Cell>();
        private Dictionary<Cell, Block> _previousBlocks;
        private Random rnd = new Random();

        public ConsoleRenderer(Block[,] map)
        {
            _blocks = new();
            _previousBlocks = new();
            Console.CursorVisible = false;
            SetPixels(map);
        }

        public bool IsExist(Cell cell)
        {
            return _blocks.ContainsKey(cell);
        }

        public Block GetPixel(Cell cell)
        {
            return _blocks[cell];
        }

        public void LeaveBlock(Cell cell)
        {
            _blocks[cell].ClearGameState();
        }

        public void SetPixel(Block block)
        {
            _blocks[block.startCell] = block;
        }

        public void SetPixel(Cell cell, BaseGameState? state)
        {
            _blocks[cell].FillGameState(state);
        }

        public void Render()
        {
            _emptyBlocks = new List<Cell>();
            foreach (var cell in _blocks)
            {
                var newBlock = _blocks[cell.Key];
                Block? oldBlock = _previousBlocks.GetValueOrDefault(cell.Key, null);
                if (!newBlock.Equals(oldBlock) || newBlock.NeedRender)
                {
                    foreach (var c in newBlock.cells)
                    {
                        Console.SetCursorPosition(c.Key.X, c.Key.Y);
                        Console.ForegroundColor = newBlock.GetColor();
                        Console.BackgroundColor = newBlock.BackgroundColor;
                        var chars = c.Value;
                        Console.Write(chars);
                    }
                    newBlock.NeedRender = false;
                    _previousBlocks[cell.Key] = (Block)newBlock.Clone();
                }
                if (newBlock.Walkable)
                {
                    _emptyBlocks.Add(newBlock.startCell);
                }
            }
        }

        private void SetPixels(Block[,] map)
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(0); j++)
                {
                    SetPixel(map[i, j]);
                }
            }
        }

        public bool IsWalkable(Cell cell)
        {
            if (!_blocks.ContainsKey(cell))
            { 
                return false; 
            }
            return _blocks[cell].IsBlockWalkable();
        }

        public bool IsProjectileWalkable(Cell cell)
        {
            if (!_blocks.ContainsKey(cell))
            { 
                return false; 
            }
            return _blocks[cell].GetProjectileWalkable();
        }

        public Cell? GetRandomEmptyBlock()
        {
            if (_emptyBlocks.Count <= 0)
            {
                return null;
            }
            return _emptyBlocks[rnd.Next(_emptyBlocks.Count)];
        }

    }
}
