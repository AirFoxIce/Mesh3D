using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Scene
{
    // Грань для отрисовки
    public class DrawFace
    {
        public List<Point3D> Points { get; }

        public DrawFace(List<Point3D> points)
        {
            Points = points;
        }
    }
}
