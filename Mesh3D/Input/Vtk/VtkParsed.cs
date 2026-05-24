using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Vtk
{
    public class VtkParsed
    {
        public List<Point3D> Points { get; }

        public List<int[]> Cells { get; }

        public List<int> CellTypes { get; }

        public VtkParsed()
        {
            Points = new List<Point3D>();
            Cells = new List<int[]>();
            CellTypes = new List<int>();
        }
    }
}
