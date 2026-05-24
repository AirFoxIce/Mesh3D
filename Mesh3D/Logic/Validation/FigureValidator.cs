using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Validation
{
    public class FigureValidator
    {
        public ValidationResult Validate(
            Mesh meshA,
            Mesh meshB,
            Guides guides)
        {
            var result = new ValidationResult();

            if (meshA == null)
            {
                result.AddError("Первая сетка не задана.");
                return result;
            }

            if (meshB == null)
            {
                result.AddError("Вторая сетка не задана.");
                return result;
            }

            if (guides == null)
            {
                result.AddError("Направляющие не заданы.");
                return result;
            }

            CheckMeshes(meshA, meshB, result);
            CheckGuides(meshA, meshB, guides, result);

            return result;
        }

        private void CheckMeshes(
            Mesh meshA,
            Mesh meshB,
            ValidationResult result)
        {
            var verticesA = meshA.GetVertices();
            var verticesB = meshB.GetVertices();

            if (verticesA.Count == 0)
                result.AddError("Первая сетка не содержит вершин.");

            if (verticesB.Count == 0)
                result.AddError("Вторая сетка не содержит вершин.");

            if (verticesA.Count != verticesB.Count)
            {
                result.AddError(
                    "Сетки должны содержать одинаковое число вершин.");
            }

            if (!AreIsomorphic(meshA, meshB))
            {
                result.AddError("Сетки не изоморфны.");
            }
        }

        private void CheckGuides(
            Mesh meshA,
            Mesh meshB,
            Guides guides,
            ValidationResult result)
        {
            var verticesA = meshA.GetVertices();
            var verticesB = meshB.GetVertices();
            var guideList = guides.Items.ToList();

            if (guideList.Count != verticesA.Count)
            {
                result.AddError(
                    "Число направляющих должно совпадать с числом вершин сетки.");
            }

            if (guideList.Count == 0)
            {
                result.AddError("Список направляющих пуст.");
                return;
            }

            int pointCount = guideList[0].Points.Count();

            if (pointCount < 2)
            {
                result.AddError(
                    "Каждая направляющая должна содержать минимум две точки.");
            }

            var pointsA = BuildPointSet(verticesA);
            var pointsB = BuildPointSet(verticesB);

            foreach (var guide in guideList)
            {
                var points = guide.Points.ToList();

                if (points.Count < 2)
                {
                    result.AddError(
                        "Обнаружена направляющая без начала или конца.");
                    continue;
                }

                var start = points.First();
                var end = points.Last();

                if (!ContainsPoint(pointsA, start))
                {
                    result.AddError(
                        "Начало направляющей не принадлежит первой сетке.");
                }

                if (!ContainsPoint(pointsB, end))
                {
                    result.AddError(
                        "Конец направляющей не принадлежит второй сетке.");
                }

                if (points.Count != pointCount)
                {
                    result.AddError(
                        "Все направляющие должны содержать одинаковое число точек.");
                }
            }
        }

        private bool AreIsomorphic(Mesh meshA, Mesh meshB)
        {
            var degreesA = BuildDegreeList(meshA);
            var degreesB = BuildDegreeList(meshB);

            if (degreesA.Count != degreesB.Count)
                return false;

            for (int i = 0; i < degreesA.Count; i++)
            {
                if (degreesA[i] != degreesB[i])
                    return false;
            }

            return true;
        }

        private List<int> BuildDegreeList(Mesh mesh)
        {
            return mesh.GetVertices()
                .Select(v => mesh.GetAdjacentVertexIds(v.Id).Count)
                .OrderBy(x => x)
                .ToList();
        }

        private HashSet<string> BuildPointSet(List<Vertex> vertices)
        {
            return vertices
                .Select(v => GetPointKey(v.Point))
                .ToHashSet();
        }

        private bool ContainsPoint(HashSet<string> points, Core.Geometry.Point3D point)
        {
            return points.Contains(GetPointKey(point));
        }

        private string GetPointKey(Core.Geometry.Point3D point)
        {
            return $"{point.X:F6}_{point.Y:F6}_{point.Z:F6}";
        }
    }
}
