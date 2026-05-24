using Mesh3D.Core.Geometry;
using Mesh3D.Core.Meshes;
using Mesh3D.Rendering.Scene;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Mapping
{
    // Переводит Mesh в DrawMesh
    public static class MeshMap
    {
        public static DrawMesh Map(Mesh mesh, DrawMeshKind kind)
        {
            var points = GetPoints(mesh);
            var lines = GetLines(mesh);
            var faces = GetFaces(mesh);

            return new DrawMesh(points, lines, faces, kind);
        }

        private static List<DrawPoint> GetPoints(Mesh mesh)
        {
            return mesh.Vertices
                .Select(vertex => new DrawPoint(vertex.Point))
                .ToList();
        }

        private static List<DrawLine> GetLines(Mesh mesh)
        {
            var lines = new List<DrawLine>();
            var edgeKeys = new HashSet<string>();

            foreach (var face in mesh.Faces)
            {
                AddEdges(mesh, face, lines, edgeKeys);
            }

            return lines;
        }

        private static void AddEdges(
            Mesh mesh,
            Face face,
            List<DrawLine> lines,
            HashSet<string> edgeKeys)
        {
            var ids = face.VertexIds;

            for (int i = 0; i < ids.Count; i++)
            {
                int firstId = ids[i];
                int secondId = ids[(i + 1) % ids.Count];

                string key = GetKey(firstId, secondId);

                if (edgeKeys.Contains(key))
                    continue;

                Point3D first = mesh.GetVertex(firstId).Point;
                Point3D second = mesh.GetVertex(secondId).Point;

                lines.Add(new DrawLine(first, second));
                edgeKeys.Add(key);
            }
        }

        private static string GetKey(int firstId, int secondId)
        {
            if (firstId < secondId)
                return firstId + "_" + secondId;

            return secondId + "_" + firstId;
        }

        private static List<DrawFace> GetFaces(Mesh mesh)
        {
            var faces = new List<DrawFace>();

            foreach (var face in mesh.Faces)
            {
                var points = face.VertexIds
                    .Select(id => mesh.GetVertex(id).Point)
                    .ToList();

                faces.Add(new DrawFace(points));
            }

            return faces;
        }
    }
}
