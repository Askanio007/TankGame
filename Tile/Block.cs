using Tank.GamePlay;

namespace Tank
{

    public abstract class Block : ICloneable
    {
        public KeyValuePair<Cell, char>[] cells { get; }
        public Cell startCell { get; }
        protected char[] _picture { get; set; }
        public bool Walkable { get; protected set;  }
        protected bool projectileWalkable { get; set; }
        private ConsoleColor _color;
        public ConsoleColor BackgroundColor;
        public BlockType BlockType { get; }
        public BaseGameState? GameState { get; private set; }
        public bool NeedRender { get; set; }

        public Block(Cell cell, ConsoleColor color, ConsoleColor _backgroundColor, BlockType blockType, bool walkable, bool projectileWalkable, BaseGameState? gameState, char[] chars)
        {
            this.GameState = gameState;
            this.startCell = cell;
            this.cells = new KeyValuePair<Cell, char>[8];
            this.Walkable = walkable;
            this.projectileWalkable = projectileWalkable;
            this._color = color;
            this.BackgroundColor = _backgroundColor;
            this.BlockType = blockType;
            this._picture = chars;
            this.NeedRender = false;
            RenderCells();
        }

        public Block(Cell cell, ConsoleColor color, ConsoleColor _backgroundColor, BlockType blockType, bool walkable, bool projectileWalkable, BaseGameState? gameState, char symbol) : this(cell, color, _backgroundColor, blockType, walkable, projectileWalkable, gameState, [symbol, symbol, symbol, symbol, symbol, symbol, symbol, symbol])
        {
            
        }

        public bool IsBlockWalkable()
        {
            return GameState == null ? Walkable : false;
        }

        public bool GetProjectileWalkable()
        {
            return GameState == null ? projectileWalkable : false;
        }

        public ConsoleColor GetColor()
        {
            return GameState == null ? _color : GameState.RenderSetting().Color();
        }

        public void FillGameState(BaseGameState? gameState)
        {
            GameState = gameState;
            RenderCells();
        }

        public void ClearGameState()
        {
            GameState = null;
            RenderCells();
        }

        public void SetPicture(char[] chars)
        {
            _picture = chars;
            RenderCells();
        }

        private void RenderCells()
        {
            char[] chars = GameState != null ? GameState.RenderSetting().Icon() : _picture;
            this.cells[0] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 0, startCell.Y + 0), chars[0]);
            this.cells[1] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 0, startCell.Y + 1), chars[1]);
            this.cells[2] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 1, startCell.Y + 0), chars[2]);
            this.cells[3] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 1, startCell.Y + 1), chars[3]);
            this.cells[4] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 2, startCell.Y + 0), chars[4]);
            this.cells[5] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 2, startCell.Y + 1), chars[5]);
            this.cells[6] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 3, startCell.Y + 0), chars[6]);
            this.cells[7] = new KeyValuePair<Cell, char>(new Cell(startCell.X + 3, startCell.Y + 1), chars[7]);
            this.NeedRender = true;
        }

        public virtual void OnColision(BaseGameState gameState)
        {
            if (GameState != null)
            {
                GameState = GameState.OnCollision(gameState);
            }
            if (gameState != null)
            {
                gameState.OnCollision(GameState);
            }
        }

        public static Block CreateBySymbol(char symbol, Cell cell)
        {
            switch (symbol)
            {
                case '█': return new WaterBlock(cell);
                case '▓': return new BrickBlock(cell, null, 2);
                default: return new EmptyBlock(cell, null);
            }
        }

        

        public object Clone()
        {
            return (Block)this.MemberwiseClone();
        }

        public override bool Equals(object? obj)
        {
            return obj is Block block &&
                   EqualityComparer<KeyValuePair<Cell, char>[]>.Default.Equals(cells, block.cells) &&
                   EqualityComparer<Cell>.Default.Equals(startCell, block.startCell) &&
                   EqualityComparer<char[]>.Default.Equals(_picture, block._picture) &&
                   Walkable == block.Walkable &&
                   projectileWalkable == block.projectileWalkable &&
                   _color == block._color &&
                   BlockType == block.BlockType &&
                   EqualityComparer<BaseGameState?>.Default.Equals(GameState, block.GameState);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(cells, startCell, _picture, Walkable, projectileWalkable, _color, BlockType, GameState);
        }
    }
}
