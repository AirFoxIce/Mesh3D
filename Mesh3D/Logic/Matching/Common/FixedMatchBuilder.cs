using Mesh3D.Core.Geometry;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Common
{
    public class FixedMatchBuilder
    {
        private const double eps = 0.001;

        public Dictionary<int, int> Build(
            List<Vertex> sourceVertices,
            List<Vertex> targetVertices,
            Guides guides)
        {
            var result = new Dictionary<int, int>();
            var usedTargets = new HashSet<int>();

            foreach (var guide in guides.Items)
            {
                var start = guide.GetStartPoint();
                var end = guide.GetEndPoint();

                var source = Find(sourceVertices, start);
                var target = Find(targetVertices, end);

                if (result.ContainsKey(source.Id))
                    throw new InvalidOperationException("source уже задан");

                if (usedTargets.Contains(target.Id))
                    throw new InvalidOperationException("target уже занят");

                result[source.Id] = target.Id;
                usedTargets.Add(target.Id);
            }

            return result;
        }

        private Vertex Find(List<Vertex> vertices, Point3D point)
        {
            foreach (var v in vertices)
            {
                if (IsClose(v.Point, point))
                    return v;
            }

            throw new InvalidOperationException("вершина не найдена");
        }

        private bool IsClose(Point3D a, Point3D b)
        {
            return Math.Abs(a.X - b.X) < eps
                && Math.Abs(a.Y - b.Y) < eps
                && Math.Abs(a.Z - b.Z) < eps;
        }
    }
}
