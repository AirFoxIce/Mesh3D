using Mesh3D.Core.Geometry;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgeBorderFinder
    {
        private const double Eps = 1e-5;

        public List<int> Find(
            Mesh source,
            Mesh bridge)
        {
            List<int> result = new List<int>();

            foreach (Vertex bridgeVertex in bridge.Vertices)
            {
                if (HasPoint(source, bridgeVertex.Point))
                    result.Add(bridgeVertex.Id);
            }

            return result
                .OrderBy(id => id)
                .ToList();
        }

        private bool HasPoint(
            Mesh mesh,
            Point3D point)
        {
            foreach (Vertex vertex in mesh.Vertices)
            {
                if (SamePoint(vertex.Point, point))
                    return true;
            }

            return false;
        }

        private bool SamePoint(
            Point3D first,
            Point3D second)
        {
            return Math.Abs(first.X - second.X) < Eps
                && Math.Abs(first.Y - second.Y) < Eps
                && Math.Abs(first.Z - second.Z) < Eps;
        }
    }
}
