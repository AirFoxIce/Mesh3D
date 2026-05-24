using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Scene
{
    // Направляющая для отрисовки
    public class DrawGuide
    {
        public List<Point3D> Points { get; }
        public bool IsKnown { get; }

        public DrawGuide(List<Point3D> points, bool isKnown)
        {
            Points = points;
            IsKnown = isKnown;
        }
    }
}
