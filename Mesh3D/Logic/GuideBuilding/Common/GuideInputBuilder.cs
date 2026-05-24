using Mesh3D.Core.Geometry;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.GuideBuilding.Common
{
    public class GuideInputBuilder
    {
        public GuideInput Build(
            Mesh meshA,
            Mesh meshB,
            Guides knownGuides)
        {
            Validate(meshA, meshB, knownGuides);

            var sourcePoints = BuildPointMap(meshA);
            var targetPoints = BuildPointMap(meshB);

            return new GuideInput(sourcePoints, targetPoints, knownGuides);
        }

        private void Validate(
            Mesh meshA,
            Mesh meshB,
            Guides knownGuides)
        {
            if (meshA == null)
                throw new ArgumentNullException(nameof(meshA));

            if (meshB == null)
                throw new ArgumentNullException(nameof(meshB));

            if (knownGuides == null)
                throw new ArgumentNullException(nameof(knownGuides));

            if (meshA.GetVertices().Count != meshB.GetVertices().Count)
            {
                throw new InvalidOperationException(
                    "Сетки должны содержать одинаковое число вершин.");
            }
        }

        private Dictionary<int, Point3D> BuildPointMap(Mesh mesh)
        {
            return mesh
                .GetVertices()
                .OrderBy(v => v.Id)
                .ToDictionary(v => v.Id, v => v.Point);
        }
    }
}
