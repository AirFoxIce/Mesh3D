using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Indexing
{
    public static class MeshReindexer
    {
        public static Mesh Reindex(Mesh mesh, Dictionary<int, int> idMap)
        {
            Validate(mesh, idMap);

            var result = new Mesh();

            AddReindexedVertices(result, mesh, idMap);
            AddReindexedFaces(result, mesh, idMap);

            return result;
        }

        private static void Validate(Mesh mesh, Dictionary<int, int> idMap)
        {
            if (mesh == null)
                throw new ArgumentNullException(nameof(mesh));

            if (idMap == null)
                throw new ArgumentNullException(nameof(idMap));

            var vertices = mesh.GetVertices();

            if (vertices.Count == 0)
                throw new InvalidOperationException("Сетка не содержит вершин.");

            if (idMap.Count != vertices.Count)
            {
                throw new InvalidOperationException(
                    "Карта переиндексации должна покрывать все вершины сетки.");
            }

            foreach (var vertex in vertices)
            {
                if (!idMap.ContainsKey(vertex.Id))
                {
                    throw new InvalidOperationException(
                        $"Для вершины {vertex.Id} не найден новый id.");
                }
            }

            if (idMap.Values.Distinct().Count() != idMap.Count)
            {
                throw new InvalidOperationException(
                    "Новые id должны быть уникальными.");
            }
        }

        private static void AddReindexedVertices(
            Mesh result,
            Mesh mesh,
            Dictionary<int, int> idMap)
        {
            foreach (var vertex in mesh.GetVertices().OrderBy(v => v.Id))
            {
                int newId = idMap[vertex.Id];
                var newVertex = new Vertex(newId, vertex.Point);

                result.AddVertex(newVertex);
            }
        }

        private static void AddReindexedFaces(
            Mesh result,
            Mesh mesh,
            Dictionary<int, int> idMap)
        {
            foreach (var face in mesh.GetFaces())
            {
                var newIds = new List<int>();

                foreach (var oldId in face.VertexIds)
                {
                    if (!idMap.ContainsKey(oldId))
                    {
                        throw new InvalidOperationException(
                            $"В face встретился id {oldId}, которого нет в карте переиндексации.");
                    }

                    newIds.Add(idMap[oldId]);
                }

                var newFace = new Face(newIds);
                result.AddFace(newFace);
            }
        }
    }
}
