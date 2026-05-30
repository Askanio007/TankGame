using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Tank.Render;

namespace Tank.GamePlay
{
    class EnemyGameplayState : BaseGameState
    {
        private Cell _position;
        private Cell? _targetCell;
        private ProjectileGameplayState? _projectile;
        private ConsoleRenderer _renderer;
        private Cell _startCell;
        private Direction _currentDir;
        private int[] dx = { -4, 0, 4, 0 };
        private int[] dy = { 0, 2, 0, -2 };
        private float _timeToMove;
        private float timeStep = 3f;

        private float _timeToShoot;
        private float timeShootStep = 1f;
        public bool IsDead { get; private set; }
        private Dictionary<Direction, ConsoleRenderSetting> _renderSetting;

        public EnemyGameplayState(ConsoleRenderer renderer, Cell startCell)
        {
            _renderer = renderer;
            _startCell = startCell;
            _renderSetting = new();
            _renderSetting.Add(Direction.Up, new EnemyTankConsoleRenderSetting(Direction.Up));
            _renderSetting.Add(Direction.Stop, new EnemyTankConsoleRenderSetting(Direction.Stop));
            _renderSetting.Add(Direction.Down, new EnemyTankConsoleRenderSetting(Direction.Down));
            _renderSetting.Add(Direction.Left, new EnemyTankConsoleRenderSetting(Direction.Left));
            _renderSetting.Add(Direction.Right, new EnemyTankConsoleRenderSetting(Direction.Right));
            Reset();
        }

        public override void Reset()
        {
            _position = _startCell;
            _renderer.SetPixel(_position, this);
            _projectile = null;
            _currentDir = Direction.Up;
            IsDead = false;
            _targetCell = _renderer.GetRandomEmptyBlock();
        }

        private Direction CalcDirection(Cell newCell)
        {
            var currentCell = _position;
            if (newCell.X != currentCell.X)
            {
                return newCell.X > currentCell.X ? Direction.Right : Direction.Left;
            } 
            else if (newCell.Y != currentCell.Y)
            {
                return newCell.Y > currentCell.Y ? Direction.Down : Direction.Up;
            } 
            else
            {
                return _currentDir;
            }

        }

        public override void Update(float deltaTime)
        {
            if (IsDead) return; 
            _timeToMove = _timeToMove - deltaTime;
            
            if (_timeToMove <= 0)
            {
                if (_targetCell == null || _targetCell.Equals(_position))
                {
                    _targetCell = _renderer.GetRandomEmptyBlock();
                }
                var path = FindPath();
                if (path != null && path.Count > 1)
                {
                    var target = path[1];
                    var newCell = new Cell(target.X, target.Y);
                    _currentDir = CalcDirection(newCell);
                    if (_renderer.IsWalkable(newCell))
                    {
                        _renderer.LeaveBlock(_position);
                        _position = newCell;
                        _renderer.SetPixel(_position, this);
                    }
                    else 
                    {
                        _targetCell = _renderer.GetRandomEmptyBlock();
                    }
                }
                else
                {
                    _targetCell = _renderer.GetRandomEmptyBlock();
                }
                _timeToMove = 1 / timeStep;
            }
            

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

            
            _timeToShoot = _timeToShoot - deltaTime;
            if (_projectile == null && _timeToShoot <= 0)
            {
                var startCell = _position;
                _timeToShoot = 1 / timeShootStep;
                foreach (var direction in Enum.GetValues<Direction>())
                {
                    if (direction == Direction.Stop)
                    {
                        continue;
                    }
                    var nextCell = ShiftTo(startCell, direction);
                    while (true)
                    {
                        var result = _renderer.IsExist(nextCell);
                        if (!result)
                        {
                            break;
                        }
                        var block = _renderer.GetPixel(nextCell);
                        if (block.GameState != null && block.GameState is TankGameplayState)
                        {
                            _currentDir = direction;
                            _renderer.SetPixel(_position, this);
                            Shoot(direction);
                            return;
                        }
                        if (!block.Walkable && !block.GetProjectileWalkable())
                        {
                            break;
                        }
                        nextCell = ShiftTo(nextCell, direction);
                    }

                }
                Shoot(_currentDir);

            }

        }

        public void Shoot(Direction direction)
        {
            if (_projectile == null)
            {
                _projectile = new ProjectileGameplayState(ShiftTo(_position, direction), direction, _renderer, ProjectileType.Enemy);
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
                default: throw new InvalidDataException($"Invlide direction {direction}");
            }
        }

        public override BaseGameState? OnCollision(BaseGameState gameState)
        {
            if (gameState is ProjectileGameplayState state)
            {
                if (state.ProjectileType == ProjectileType.Player)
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



        public List<Node> FindPath()
        {
            if (_targetCell == null)
            {
                return new List<Node>();
            }
            Node startNode = new Node(_position.X, _position.Y);
            Node targetNode = new Node(_targetCell.Value.X, _targetCell.Value.Y);

            List<Node> openNode = new List<Node>() { startNode };
            List<Node> closedList = new List<Node>() { };

            while (openNode.Count > 0)
            {
                Node currentNode = openNode[0];
                foreach (Node node in openNode)
                {
                    if (node.Value < currentNode.Value)
                        currentNode = node;
                }

                openNode.Remove(currentNode);
                closedList.Add(currentNode);
                if (currentNode.X == targetNode.X && currentNode.Y == targetNode.Y)
                {
                    List<Node> result = new();
                    while (currentNode != null)
                    {
                        result.Add(currentNode);
                        currentNode = currentNode.Parent;
                    }
                    result.Reverse();
                    return result;
                }

                for (int i = 0; i < dx.Length; i++)
                {
                    int newX = currentNode.X + dx[i];
                    int newY = currentNode.Y + dy[i];
                    var newCell = new Cell(newX, newY);
                    if (!_renderer.IsExist(newCell))
                    {
                        continue;
                    }
                    var block = _renderer.GetPixel(newCell);
                    if (block.Walkable)
                    {
                        Node neighbor = new Node(newX, newY);
                        if (closedList.Contains(neighbor))
                            continue;

                        neighbor.Parent = currentNode;
                        neighbor.CalculateEstimate(targetNode.X, targetNode.Y);
                        neighbor.CalculateValue();
                        openNode.Add(neighbor);
                    }
                }
            }
            return null;
        }

        public override ConsoleRenderSetting RenderSetting()
        {
            return _renderSetting[_currentDir];
        }
    }

}
