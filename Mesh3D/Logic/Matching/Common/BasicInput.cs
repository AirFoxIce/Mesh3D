using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Common
{
    public class BasicInput
    {
        public List<Vertex> sourceVertices { get; } // точки из A
        public List<Vertex> targetVertices { get; } // точки из B
        public Dictionary<int, int> fixedMatches { get; } // зафиксированные пары

        public BasicInput(
            List<Vertex> sourceVertices,
            List<Vertex> targetVertices,
            Dictionary<int, int> fixedMatches)
        {
            this.sourceVertices = sourceVertices ?? throw new ArgumentNullException(nameof(sourceVertices));
            this.targetVertices = targetVertices ?? throw new ArgumentNullException(nameof(targetVertices));
            this.fixedMatches = fixedMatches ?? throw new ArgumentNullException(nameof(fixedMatches));
        }
    }
}
