using System;
using System.Collections.Generic;
using System.Text;
using Tank.Render;

namespace Tank.GamePlay
{
    class TankGameplayState : BaseGameState
    {
        private Cell _position;
        private Direction _currentDir;
        private Cell _startCell;
        private Direction _lastDir;
        private ConsoleRenderer _renderer;
        private ProjectileGameplayState? _projectile;
        private Dictionary<Direction, ConsoleRenderSetting> _renderSetting;
        public bool IsDead { get; private set; }

        public TankGameplayState(ConsoleRenderer renderer, Cell startCell)
        {
            this._renderer = renderer;
            this._startCell = startCell;
            _renderSetting = new();
            _renderSetting.Add(Direction.Up, new PlayerTankConsoleRenderSetting(Direction.Up));
            _renderSetting.Add(Direction.Stop, new PlayerTankConsoleRenderSetting(Direction.Stop));
            _renderSetting.Add(Direction.Down, new PlayerTankConsoleRenderSetting(Direction.Down));
            _renderSetting.Add(Direction.Left, new PlayerTankConsoleRenderSetting(Direction.Left));
            _renderSetting.Add(Direction.Right, new PlayerTankConsoleRenderSetting(Direction.Right));
            Reset();
        }

        public override void Reset()
        {
            _currentDir = Direction.Right;
            _position = _startCell;
            _renderer.SetPixel(_position, this);
            _projectile = null;
            IsDead = false;
        }

        public override void Update(float deltaTime)
        {
            if (_projectile != null)
            {
                if (_projectile.IsDead)
                {
                    _projectile = null;
                }
                else
                {
                    _projectile.Update(deltaTime);
                }
            }


            if (_currentDir == Direction.Stop)
            {
                return;
            }
            var newCell = ShiftTo(_position, _currentDir);
            if (_renderer.IsWalkable(newCell))
            {
                _renderer.LeaveBlock(_position);
                _position = newCell;
            }
            _renderer.SetPixel(_position, this);
            _lastDir = _currentDir;
            _currentDir = Direction.Stop;
        }

        public void SetDirection(Direction dir)
        {
            this._currentDir = dir;
        }

        public void Shoot()
        {
            if (_projectile == null)
            {
                _projectile = new ProjectileGameplayState(ShiftTo(_position, _lastDir), _lastDir, _renderer, ProjectileType.Player);
            }
        }

        private Cell ShiftTo(Cell current, Direction direction)
        {
            switch (direction)
            {
                case Direction.Left: return new Cell(current.X - 4, current.Y);
                case Direction.Right: return new Cell(current.X + 4, current.Y);
                case Direction.Up: return new Cell(current.X, current.Y - 2);
                case Direction.Down: return new Cell(current.X, current.Y + 2);
                default: throw new InvalidDataException($"Invalid direction {_currentDir}");
            }
        }

        public override BaseGameState? OnCollision(BaseGameState gameState)
        {
            if (gameState is ProjectileGameplayState state)
            {
                if (state.ProjectileType == ProjectileType.Enemy)
                {
                    IsDead = true;
                    if (_projectile != null)
                    {
                        _projectile.Destroy();
                    }
                    return null;
                }

            }

            return this;
        }

        public override ConsoleRenderSetting RenderSetting()
        {
            return _renderSetting[_currentDir];
        }
    }

}
