using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Scene
{
    // Точка для отрисовки
    public class DrawPoint
    {
        public Point3D Position { get; }

        public DrawPoint(Point3D position)
        {
            Position = position;
        }
    }
}
