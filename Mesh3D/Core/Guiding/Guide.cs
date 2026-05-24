using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mesh3D.Core.Geometry;

namespace Mesh3D.Core.Guiding
{
    public class Guide
    {
        private readonly List<Point3D> _points = new List<Point3D>();

        public IEnumerable<Point3D> Points => _points;

        public void AddPoint(Point3D point)
        {
            _points.Add(point);
        }

        public Point3D GetStartPoint()
        {
            return _points[0];
        }

        public Point3D GetEndPoint()
        {
            return _points[_points.Count - 1];
        }

        public bool StartsAt(Point3D point)
        {
            if (_points.Count == 0)
                return false;

            return _points[0].IsEqual(point);
        }

        public bool EndsAt(Point3D point)
        {
            var last = _points[_points.Count - 1];

            return last.X == point.X &&
                   last.Y == point.Y &&
                   last.Z == point.Z;
        }

        public Guide Clone()
        {
            var copy = new Guide();

            foreach (var point in _points)
            {
                copy.AddPoint(point);
            }

            return copy;
        }

        public List<Point3D> ToList()
        {
            return _points.ToList();
        }

        public int Count => _points.Count;
    }
}