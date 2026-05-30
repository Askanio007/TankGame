using Tank.GamePlay;

namespace Tank
{
    public class BrickBlock : Block
    {
        private int _health;
        public static char BRICK_BLOCK_SYMBOL = '▓';
        public BrickBlock(Cell cell, BaseGameState? gameState, int health) : base(cell, ConsoleColor.Cyan, ConsoleColor.Cyan, BlockType.Brick, false, false, gameState, BRICK_BLOCK_SYMBOL)
        {
            _health = health;
        }

        public override void OnColision(BaseGameState gameState)
        {
            base.OnColision(gameState);
            if (_health > 0)
            {
                BackgroundColor = ConsoleColor.Black;
                _health = _health - 1;
                if (_health <= 0)
                {
                    Walkable = true;
                    projectileWalkable = true;
                }
                SetPicture(GetRender());
            }
        }

        private char[] GetRender()
        {
            switch(_health)
            {
                case 1: return ['▓', ' ', ' ', '▓', '▓', ' ', ' ', '▓'];
                case 2: return ['▓', '▓', '▓', '▓', '▓', '▓', '▓', '▓'];
                default: return [' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '];
            }
        }

        public override bool Equals(object? obj)
        {
            return obj is BrickBlock _block && base.Equals(_block) && _health == _block._health;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(cells, startCell, _picture, Walkable, projectileWalkable, BlockType, GameState, _health);
        }
    }
}
