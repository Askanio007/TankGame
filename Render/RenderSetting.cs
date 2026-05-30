using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tank.GamePlay;

namespace Tank.Render
{

    public class PlayerTankConsoleRenderSetting : TankConsoleRenderSetting
    {
        public PlayerTankConsoleRenderSetting(Direction direction) : base(direction)
        {
        }

        public override ConsoleColor Color()
        {
            return ConsoleColor.Green;
        }
    }

    public class EnemyTankConsoleRenderSetting : TankConsoleRenderSetting
    {
        public EnemyTankConsoleRenderSetting(Direction direction) : base(direction)
        {
        }

        public override ConsoleColor Color()
        {
            return ConsoleColor.Red;
        }
    }

    public class ProjectileConsoleRenderSetting : ConsoleRenderSetting
    {

        public override ConsoleColor Color()
        {
            return ConsoleColor.Yellow;
        }

        public override char[] Icon()
        {
            return [' ', ' ', 'o', ' ', ' ', ' ', ' ', ' '];
        }
    }

    public abstract class TankConsoleRenderSetting : ConsoleRenderSetting
    {
        public Direction Direction { get; }
        protected TankConsoleRenderSetting(Direction direction)
        {
            this.Direction = direction;
        }
        public override abstract ConsoleColor Color();

        public override char[] Icon()
        {
            switch (Direction)
            {
                case Direction.Right: return ['╔', '╚', '═', '═', '╗', '╝', '_', ' '];
                case Direction.Stop: return ['╔', '╚', '═', '═', '╗', '╝', '_', ' '];
                case Direction.Left: return ['_', ' ', '╔', '╚', '═', '═', '╗', '╝',];
                case Direction.Down: return ['╔', '╚', '═', '╦', '╗', '╝', ' ', ' '];
                case Direction.Up: return ['╔', '╚', '╩', '═', '╗', '╝', ' ', ' '];
                default: throw new InvalidDataException($"Invlide direction {Direction}");
            }
        }
    }

    public abstract class ConsoleRenderSetting
    {
        public abstract char[] Icon();
        public abstract ConsoleColor Color();
    }
}
