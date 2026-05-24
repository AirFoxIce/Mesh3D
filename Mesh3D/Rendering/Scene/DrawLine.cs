using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Scene
{
    // Линия для отрисовки
    public class DrawLine
    {
        public Point3D Start { get; }
        public Point3D End { get; }

        public DrawLine(Point3D start, Point3D end)
        {
            Start = start;
            End = end;
        }
    }
}
