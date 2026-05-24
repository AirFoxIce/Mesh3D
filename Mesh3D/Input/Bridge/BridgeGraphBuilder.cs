using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgeGraphBuilder
    {
        public BridgeGraph Build(Mesh bridge)
        {
            BridgeGraph graph = new BridgeGraph();

            foreach (Vertex vertex in bridge.Vertices)
                graph.AddVertex(vertex.Id);

            foreach (Face face in bridge.Faces)
                AddFaceEdges(graph, face);

            return graph;
        }

        private void AddFaceEdges(
            BridgeGraph graph,
            Face face)
        {
            IReadOnlyList<int> ids = face.VertexIds;

            for (int i = 0; i < ids.Count; i++)
            {
                int firstId = ids[i];
                int secondId = ids[(i + 1) % ids.Count];

                graph.AddEdge(firstId, secondId);
            }
        }
    }
}
