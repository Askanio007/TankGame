using System;
using System.Collections.Generic;
using System.Text;

namespace Tank.Input
{
    internal class ConsoleInput
    {
        private List<IArrowListener> arrowListeners = new();
        

        public void Subscribe(IArrowListener listener)
        {
            arrowListeners.Add(listener);
        }


        public void Update()
        {
            if (!Console.KeyAvailable)
                return;

            var key = Console.ReadKey(true);
            foreach (var a in arrowListeners)
            {
                switch (key.Key)
                {
                    case ConsoleKey.W:
                    case ConsoleKey.UpArrow:
                        a.OnArrowUp(); break;
                    case ConsoleKey.A:
                    case ConsoleKey.LeftArrow:
                        a.OnArrowLeft(); break;
                    case ConsoleKey.S:
                    case ConsoleKey.DownArrow:
                        a.OnArrowDown(); break;
                    case ConsoleKey.D:
                    case ConsoleKey.RightArrow:
                        a.OnArrowRight(); break;
                    case ConsoleKey.Spacebar: a.Shoot(); break;
                }    
            }
        }
    }
}
