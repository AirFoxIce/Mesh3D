using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Core.Meshes
{
    public class Face
    {
        private readonly List<int> _vertexIds;

        public IReadOnlyList<int> VertexIds => _vertexIds;

        public bool IsTriangle => _vertexIds.Count == 3;
        public bool IsQuad => _vertexIds.Count == 4;

        public Face(IEnumerable<int> vertexIds)
        {
            _vertexIds = new List<int>(vertexIds);
        }

        public List<FaceSide> GetSides()
        {
            var result = new List<FaceSide>();

            for (int i = 0; i < VertexIds.Count; i++)
            {
                int startId = VertexIds[i];
                int endId = VertexIds[(i + 1) % VertexIds.Count];

                result.Add(new FaceSide(startId, endId));
            }

            return result;
        }
    }
}
