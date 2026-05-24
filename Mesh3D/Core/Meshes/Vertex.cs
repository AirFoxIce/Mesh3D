using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mesh3D.Core.Geometry;

namespace Mesh3D.Core.Meshes
{
    public class Vertex
    {
        public int Id { get; }
        public Point3D Point { get; }

        public Vertex(int id, Point3D position)
        {
            Id = id;
            Point = position;
        }
    }
}