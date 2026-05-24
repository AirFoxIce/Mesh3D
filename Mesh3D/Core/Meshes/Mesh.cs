using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Core.Meshes
{
    public class Mesh
    {
        private readonly Dictionary<int, Vertex> _vertices = new Dictionary<int, Vertex>();
        private readonly List<Face> _faces = new List<Face>();

        public IEnumerable<Vertex> Vertices => _vertices.Values;
        public IEnumerable<Face> Faces => _faces;

        public void AddVertex(Vertex vertex)
        {
            _vertices[vertex.Id] = vertex;
        }

        public void AddFace(Face face)
        {
            _faces.Add(face);
        }

        public Vertex GetVertex(int id)
        {
            return _vertices[id];
        }

        public List<Vertex> GetVertices()
        {
            return _vertices.Values.ToList();
        }

        public List<Face> GetFaces()
        {
            return _faces.ToList();
        }

        public HashSet<int> GetAdjacentVertexIds(int vertexId)
        {
            var result = new HashSet<int>();

            foreach (var face in _faces)
            {
                var ids = face.VertexIds;

                for (int i = 0; i < ids.Count; i++)
                {
                    if (ids[i] != vertexId)
                        continue;

                    int prev = ids[(i - 1 + ids.Count) % ids.Count];
                    int next = ids[(i + 1) % ids.Count];

                    result.Add(prev);
                    result.Add(next);
                }
            }

            return result;
        }

        public List<FaceSide> GetOuterSides()
        {
            var result = new List<FaceSide>();

            foreach (var face in Faces)
            {
                foreach (var side in face.GetSides())
                {
                    int count = CountSide(side);

                    if (count == 1)
                        result.Add(side);
                }
            }

            return result;
        }

        private int CountSide(FaceSide side)
        {
            int count = 0;

            foreach (var face in Faces)
            {
                foreach (var current in face.GetSides())
                {
                    if (current.SameAs(side))
                        count++;
                }
            }

            return count;
        }
    }
}