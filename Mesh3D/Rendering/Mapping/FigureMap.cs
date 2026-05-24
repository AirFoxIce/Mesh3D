using Mesh3D.Core.Figures;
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
    // Переводит Figure в рисуемые части
    public static class FigureMap
    {
        // Фигура как каркас: только сетки по слоям
        public static List<DrawMesh> ToWire(Figure figure)
        {
            return figure.Meshes
                .Select(mesh => MeshMap.Map(mesh, DrawMeshKind.Figure))
                .ToList();
        }

        // Линии каркаса между слоями фигуры
        public static List<DrawLine> ToWireLines(Figure figure)
        {
            var result = new List<DrawLine>();

            for (int i = 0; i < figure.Meshes.Count - 1; i++)
                AddLayerLines(result, figure.GetMesh(i), figure.GetMesh(i + 1));

            return result;
        }

        private static void AddLayerLines(
            List<DrawLine> result,
            Mesh first,
            Mesh second)
        {
            int offset = first.GetVertices().Count;

            foreach (var firstVertex in first.Vertices)
            {
                int secondId = firstVertex.Id + offset;

                if (!second.GetVertices().Any(v => v.Id == secondId))
                    continue;

                var secondVertex = second.GetVertex(secondId);

                result.Add(new DrawLine(
                    firstVertex.Point,
                    secondVertex.Point));
            }
        }

        // Фигура как оболочка: все боковые грани
        public static List<DrawFace> ToShell(Figure figure)
        {
            var result = new List<DrawFace>();

            AddMeshFaces(result, figure.GetMesh(0));

            for (int i = 0; i < figure.Shells.Count; i++)
                AddShell(result, figure, i);

            AddMeshFaces(result, figure.GetMesh(figure.Meshes.Count - 1));

            return result;
        }

        private static void AddMeshFaces(
    List<DrawFace> result,
    Mesh mesh)
        {
            foreach (Face face in mesh.Faces)
                result.Add(MapMeshFace(face, mesh));
        }

        private static DrawFace MapMeshFace(
            Face face,
            Mesh mesh)
        {
            var points = face.VertexIds
                .Select(id => mesh.GetVertex(id).Point)
                .ToList();

            return new DrawFace(points);
        }

        // Фигура как часть оболочки: от одной сетки до другой
        public static List<DrawFace> ToSection(
    Figure figure,
    int fromLayer,
    int toLayer)
        {
            var result = new List<DrawFace>();

            NormalizeRange(figure.Meshes.Count, ref fromLayer, ref toLayer);

            AddMeshFaces(result, figure.GetMesh(fromLayer));

            for (int i = fromLayer; i < toLayer; i++)
                AddShell(result, figure, i);

            AddMeshFaces(result, figure.GetMesh(toLayer));

            return result;
        }

        private static void NormalizeRange(
    int count,
    ref int start,
    ref int end)
        {
            int last = count - 1;

            if (start > end)
            {
                int buffer = start;
                start = end;
                end = buffer;
            }

            if (start < 0)
                start = 0;

            if (end > last)
                end = last;
        }

        private static void AddShell(
            List<DrawFace> result,
            Figure figure,
            int shellIndex)
        {
            Mesh first = figure.GetMesh(shellIndex);
            Mesh second = figure.GetMesh(shellIndex + 1);

            foreach (var face in figure.GetShell(shellIndex))
            {
                result.Add(MapFace(face, first, second));
            }
        }

        private static DrawFace MapFace(Face face, Mesh first, Mesh second)
        {
            var points = face.VertexIds
                .Select(id => GetPoint(id, first, second))
                .ToList();

            return new DrawFace(points);
        }

        private static Point3D GetPoint(int id, Mesh first, Mesh second)
        {
            foreach (var vertex in first.Vertices)
            {
                if (vertex.Id == id)
                    return vertex.Point;
            }

            foreach (var vertex in second.Vertices)
            {
                if (vertex.Id == id)
                    return vertex.Point;
            }

            throw new System.InvalidOperationException($"Vertex {id} was not found.");
        }
    }
}
