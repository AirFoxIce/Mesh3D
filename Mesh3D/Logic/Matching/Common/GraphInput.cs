using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Common
{
    public class GraphInput : BasicInput
    {
        public Dictionary<int, HashSet<int>> sourceNeighbors { get; }
        public Dictionary<int, HashSet<int>> targetNeighbors { get; }

        public GraphInput(
            List<Vertex> sourceVertices,
            List<Vertex> targetVertices,
            Dictionary<int, int> fixedMatches,
            Dictionary<int, HashSet<int>> sourceNeighbors,
            Dictionary<int, HashSet<int>> targetNeighbors)
            : base(sourceVertices, targetVertices, fixedMatches)
        {
            this.sourceNeighbors = sourceNeighbors ?? throw new ArgumentNullException(nameof(sourceNeighbors));
            this.targetNeighbors = targetNeighbors ?? throw new ArgumentNullException(nameof(targetNeighbors));
        }
    }
}
