using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.View
{
    // Точка на экране
    public class ScreenPoint
    {
        public int X { get; }
        public int Y { get; }

        public ScreenPoint(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}
