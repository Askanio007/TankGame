using System;
using System.Collections.Generic;
using System.Text;

namespace Tank.Input
{
    internal interface IArrowListener
    {
        public abstract void OnArrowUp();
        public abstract void OnArrowDown();
        public abstract void OnArrowLeft();
        public abstract void OnArrowRight();
        public abstract void Shoot();
    }
}
