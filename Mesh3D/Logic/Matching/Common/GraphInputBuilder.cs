using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Common
{
    public class GraphInputBuilder
    {
        private readonly FixedMatchBuilder matchBuilder = new FixedMatchBuilder();

        public GraphInput Build(
            Mesh sourceMesh,
            Mesh targetMesh,
            Guides guides)
        {
            if (sourceMesh == null)
                throw new ArgumentNullException(nameof(sourceMesh));

            if (targetMesh == null)
                throw new ArgumentNullException(nameof(targetMesh));

            var sourceVertices = sourceMesh.GetVertices();
            var targetVertices = targetMesh.GetVertices();

            var fixedMatches = matchBuilder.Build(
                sourceVertices,
                targetVertices,
                guides);

            var sourceNeighbors = BuildNeighbors(sourceMesh);
            var targetNeighbors = BuildNeighbors(targetMesh);

            return new GraphInput(
                sourceVertices,
                targetVertices,
                fixedMatches,
                sourceNeighbors,
                targetNeighbors);
        }

        private Dictionary<int, HashSet<int>> BuildNeighbors(Mesh mesh)
        {
            var result = new Dictionary<int, HashSet<int>>();

            foreach (var v in mesh.GetVertices())
            {
                result[v.Id] = mesh.GetAdjacentVertexIds(v.Id);
            }

            return result;
        }
    }
}
