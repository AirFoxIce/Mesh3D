using Mesh3D.Core.Geometry;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.LayerBuilding
{
    public class LayerMeshBuilder
    {
        public Mesh Build(Mesh baseMesh, Dictionary<int, Point3D> points)
        {
            var result = new Mesh();

            foreach (var vertex in baseMesh.Vertices)
            {
                var point = points[vertex.Id];
                var newVertex = new Vertex(vertex.Id, point);

                result.AddVertex(newVertex);
            }

            foreach (var face in baseMesh.Faces)
            {
                var newFace = new Face(face.VertexIds);
                result.AddFace(newFace);
            }

            return result;
        }
    }
}
