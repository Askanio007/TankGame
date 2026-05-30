using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Tank.Render;

namespace Tank.GamePlay
{
    public abstract class BaseGameState
    {
        public abstract void Update(float deltaTime);
        public abstract BaseGameState? OnCollision(BaseGameState gameState);
        public abstract ConsoleRenderSetting RenderSetting();
        public abstract void Reset();
    }
}
