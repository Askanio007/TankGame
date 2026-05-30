namespace Tank
{
    public class WaterBlock : Block
    {
        public static char WATER_BLOCK_SYMBOL = '█';
        public WaterBlock(Cell cell) : base(cell, ConsoleColor.Blue, ConsoleColor.Blue, BlockType.Water, false, true, null, WATER_BLOCK_SYMBOL)
        {
        }
    }
}
