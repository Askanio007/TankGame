using System;
using System.Collections.Generic;
using System.Text;
using Tank.GamePlay;
using Tank.Input;
using Tank.Render;

namespace Tank.GameLogic
{
    class TankGameLogic : BaseGameLogic
    {
        TankGameplayState gameplayState;
        List<EnemyGameplayState> enemyStates = new();
        public bool GameFinish { get; private set; }
        public bool PlayerLose { get; private set; }

        public TankGameLogic(ConsoleInput input, ConsoleRenderer render, Cell startCell, List<Cell> enemiesSpawn)
        {
            this.gameplayState = new TankGameplayState(render, startCell);
            foreach (var enemyCell in enemiesSpawn)
            {
                enemyStates.Add(new EnemyGameplayState(render, enemyCell));
            }
            GameFinish = false;
            PlayerLose = false;
            InitializeInput(input);
        }

        public override void Update(float deltaTime)
        {
            if (gameplayState.IsDead)
            {
                PlayerLose = true;
                return;
            }
            gameplayState.Update(deltaTime);
            GameFinish = true;
            foreach (var enemyState in enemyStates)
            {
                if (enemyState.IsDead) continue;
                enemyState.Update(deltaTime);
                GameFinish = false;
            }
        }

        public void GotoGameplay()
        {
            gameplayState.Reset();
        }

        public override void OnArrowDown()
        {
            gameplayState.SetDirection(Direction.Down);
        }

        public override void OnArrowLeft()
        {
            gameplayState.SetDirection(Direction.Left);
        }

        public override void OnArrowRight()
        {
            gameplayState.SetDirection(Direction.Right);
        }

        public override void OnArrowUp()
        {
            gameplayState.SetDirection(Direction.Up);
        }

        public override void Shoot()
        {
            gameplayState.Shoot();
        }
    }
}
