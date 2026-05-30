using Tank.GamePlay;

namespace Tank
{
    public class EmptyBlock : Block
    {
        public static char EMPTY_BLOCK_SYMBOL = ' ';

        public EmptyBlock(Cell cell, BaseGameState gameState) : base(cell, ConsoleColor.Black, ConsoleColor.Black, BlockType.Empty, true, true, gameState, EMPTY_BLOCK_SYMBOL)
        {
        }
    }
}
