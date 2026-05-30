using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tank.Render;

namespace Tank.GamePlay
{
    class ProjectileGameplayState : BaseGameState
    {

        private Cell _position;
        private Direction _dir;
        private float _timeToMove;
        private float timeStep = 6f;
        private ConsoleRenderer _renderer;
        public bool IsDead;
        private ConsoleRenderSetting _consoleRenderSetting;
        public ProjectileType ProjectileType { get; } 

        public ProjectileGameplayState(Cell cell, Direction dir, ConsoleRenderer renderer, ProjectileType projectileType)
        {
            _dir = dir;
            _renderer = renderer;
            _consoleRenderSetting = new ProjectileConsoleRenderSetting();
            IsDead = false;
            ProjectileType = projectileType;
            StepInto(cell);
        }

        public override void Reset()
        {
            _dir = Direction.Stop;
        }

        public override void Update(float deltaTime)
        {
            _timeToMove = _timeToMove - deltaTime;
            if (_timeToMove > 0 || IsDead)
            {
                return;
            }
            _timeToMove = 1 / timeStep;
            var newCell = ShiftTo(_position);
            _renderer.LeaveBlock(_position);
            StepInto(newCell);
        }

        private void StepInto(Cell newCell)
        {
            if (_renderer.IsProjectileWalkable(newCell))
            {
                _position = newCell;
                _renderer.SetPixel(_position, this);
            }
            else
            {
                if (_renderer.IsExist(newCell))
                {
                    _renderer.GetPixel(newCell).OnColision(this);
                } 
                else
                {
                    IsDead = true;
                }
            }
        }

        private Cell ShiftTo(Cell current)
        {
            switch (_dir)
            {
                case Direction.Left: return new Cell(current.X - 4, current.Y);
                case Direction.Right: return new Cell(current.X + 4, current.Y);
                case Direction.Up: return new Cell(current.X, current.Y - 2);
                case Direction.Down: return new Cell(current.X, current.Y + 2);
                default: throw new InvalidDataException($"Invlide direction {_dir}");
            }
        }

        public void Destroy()
        {
            IsDead = true;
        }


        public override BaseGameState? OnCollision(BaseGameState gameState)
        {
            IsDead = true;
            return null;
        }

        public override ConsoleRenderSetting RenderSetting()
        {
            return _consoleRenderSetting;
        }
    }

    public enum ProjectileType
    {
        Player,
        Enemy
    }
}
