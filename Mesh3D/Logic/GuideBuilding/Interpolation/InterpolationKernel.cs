using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.GuideBuilding.Interpolation
{
    // В этом классе находится сама математика интерполяции.
    // Архитектурно он скрыт внутри блока и используется только алгоритмом.
    internal static class InterpolationKernel
    {
        // Построить направляющую между start и end
        // по форме известных направляющих.
        public static List<Point3D> Build(
            Point3D start,
            Point3D end,
            List<List<Point3D>> knownGuides)
        {
            // Если известных направляющих нет,
            // интерполяцию выполнить невозможно.
            if (knownGuides == null || knownGuides.Count == 0)
                throw new ArgumentException("Должна быть хотя бы одна известная направляющая.");

            // Берём число точек из первой известной направляющей.
            int pointCount = knownGuides[0].Count;

            // В направляющей должно быть хотя бы две точки:
            // начало и конец.
            if (pointCount < 2)
                throw new ArgumentException("Направляющая должна содержать минимум 2 точки.");

            // Все известные направляющие должны иметь одинаковую длину,
            // иначе интерполяция между одинаковыми индексами невозможна.
            if (knownGuides.Any(g => g.Count != pointCount))
                throw new ArgumentException("Все известные направляющие должны иметь одинаковое число точек.");

            // Строим направляющую от начала к концу.
            var forward = BuildOneSide(start, end, knownGuides);

            // Для второго прохода разворачиваем все известные направляющие.
            var reversedGuides = knownGuides
                .Select(g =>
                {
                    // Копируем текущую направляющую.
                    var copy = new List<Point3D>(g);

                    // Разворачиваем порядок точек.
                    copy.Reverse();

                    // Возвращаем развёрнутую копию.
                    return copy;
                })
                .ToList();

            // Строим направляющую от конца к началу
            // по развёрнутым направляющим.
            var backward = BuildOneSide(end, start, reversedGuides);

            // После построения разворачиваем результат обратно.
            backward.Reverse();

            // Объединяем оба результата в одну итоговую направляющую.
            return Merge(forward, backward);
        }

        private static List<Point3D> BuildOneSide(
    Point3D start,
    Point3D end,
    List<List<Point3D>> knownGuides)
        {
            int pointCount = knownGuides[0].Count;

            var result = new List<Point3D> { start };

            for (int i = 1; i < pointCount - 1; i++)
            {
                Point3D current = result[i - 1];

                var weightedSum = new Vector(0, 0, 0);
                double weightSum = 0.0;

                foreach (var guide in knownGuides)
                {
                    Point3D previous = guide[i - 1];
                    Point3D next = guide[i];

                    double distance = current.DistanceTo(previous);

                    Vector step = previous.VectorTo(next);

                    if (distance == 0.0)
                    {
                        weightedSum = weightedSum.Add(step);
                        weightSum += 1.0;
                    }
                    else
                    {
                        double weight = 1.0 / distance;

                        weightedSum = weightedSum.Add(step.Multiply(weight));
                        weightSum += weight;
                    }
                }

                Vector averageStep = weightedSum.Multiply(1.0 / weightSum);

                result.Add(current.Add(averageStep));
            }

            result.Add(end);

            return result;
        }

        // Объединить два прохода:
        // прямой и обратный.
        private static List<Point3D> Merge(
            List<Point3D> forward,
            List<Point3D> backward)
        {
            // Общее число точек.
            int count = forward.Count;

            // Результат начинается с первой точки прямого прохода.
            var result = new List<Point3D> { forward[0] };

            // Обрабатываем только внутренние точки.
            for (int i = 1; i < count - 1; i++)
            {
                // Вес по расстоянию от начала.
                int left = i;

                // Вес по расстоянию от конца.
                int right = count - 1 - i;

                // Точка из прямого прохода.
                Point3D a = forward[i];

                // Точка из обратного прохода.
                Point3D b = backward[i];

                // Смешиваем координаты по линейным весам.
                double x = (a.X * right + b.X * left) / (left + right);
                double y = (a.Y * right + b.Y * left) / (left + right);
                double z = (a.Z * right + b.Z * left) / (left + right);

                // Добавляем объединённую точку.
                result.Add(new Point3D(x, y, z));
            }

            // Добавляем последнюю точку.
            result.Add(forward[count - 1]);

            // Возвращаем итоговую направляющую.
            return result;
        }
    }
}
