using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Vtk
{
    /* Парсит .vtk → Points + Cells (сырые данные) */
    public class VtkParser
    {
        public VtkParsed Parse(string path)
        {
            string[] lines;
            VtkParsed result;
            int index;

            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден.", path);

            lines = File.ReadAllLines(path);
            result = new VtkParsed();
            index = 0;

            while (index < lines.Length)
            {
                string line = lines[index].Trim();

                if (line.StartsWith("POINTS", StringComparison.OrdinalIgnoreCase))
                {
                    index = ReadPoints(lines, index, result);
                    continue;
                }

                if (line.StartsWith("OFFSETS", StringComparison.OrdinalIgnoreCase))
                {
                    index = ReadCells(lines, index, result);
                    continue;
                }

                if (line.StartsWith("CELL_TYPES", StringComparison.OrdinalIgnoreCase))
                {
                    index = ReadTypes(lines, index, result);
                    continue;
                }

                index++;
            }

            return result;
        }

        private int ReadPoints(string[] lines, int index, VtkParsed result)
        {
            string[] parts;
            int count;
            List<double> values;
            int pointIndex;

            parts = Split(lines[index]);
            count = int.Parse(parts[1], CultureInfo.InvariantCulture);

            index++;
            values = new List<double>();

            while (values.Count < count * 3 && index < lines.Length)
            {
                values.AddRange(
                    Split(lines[index])
                    .Select(item => double.Parse(item, CultureInfo.InvariantCulture)));

                index++;
            }

            for (pointIndex = 0; pointIndex < count; pointIndex++)
            {
                result.Points.Add(new Point3D(
                    values[pointIndex * 3],
                    values[pointIndex * 3 + 1],
                    values[pointIndex * 3 + 2]));
            }

            return index;
        }

        private int ReadCells(string[] lines, int index, VtkParsed result)
        {
            List<int> offsets;
            List<int> ids;
            int cellIndex;
            int start;
            int end;

            offsets = new List<int>();
            ids = new List<int>();

            index++;

            while (index < lines.Length &&
                   !lines[index].Trim().StartsWith("CONNECTIVITY", StringComparison.OrdinalIgnoreCase))
            {
                offsets.AddRange(Split(lines[index]).Select(int.Parse));
                index++;
            }

            if (index >= lines.Length)
                throw new InvalidOperationException("Не найден блок CONNECTIVITY.");

            index++;

            while (index < lines.Length &&
                   !lines[index].Trim().StartsWith("CELL_TYPES", StringComparison.OrdinalIgnoreCase))
            {
                ids.AddRange(Split(lines[index]).Select(int.Parse));
                index++;
            }

            for (cellIndex = 1; cellIndex < offsets.Count; cellIndex++)
            {
                start = offsets[cellIndex - 1];
                end = offsets[cellIndex];

                result.Cells.Add(ids.Skip(start).Take(end - start).ToArray());
            }

            return index;
        }

        private int ReadTypes(string[] lines, int index, VtkParsed result)
        {
            index++;

            while (index < lines.Length)
            {
                string line = lines[index].Trim();

                if (line.Length == 0)
                {
                    index++;
                    continue;
                }

                if (IsHeader(line))
                    break;

                result.CellTypes.AddRange(Split(line).Select(int.Parse));
                index++;
            }

            return index;
        }

        private bool IsHeader(string line)
        {
            return line.StartsWith("POINTS", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("OFFSETS", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("CONNECTIVITY", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("CELL_TYPES", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("POINT_DATA", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("CELL_DATA", StringComparison.OrdinalIgnoreCase);
        }

        private string[] Split(string line)
        {
            return line.Split(
                new[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
