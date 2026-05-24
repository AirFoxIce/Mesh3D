using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mesh3D.Core.Geometry;

namespace Mesh3D.Core.Guiding
{
    public class Guides
    {
        private readonly List<Guide> _items = new List<Guide>();

        public IEnumerable<Guide> Items => _items;

        public int Count => _items.Count;

        public bool IsEmpty => _items.Count == 0;

        public void Add(Guide guide)
        {
            _items.Add(guide);
        }

        public Guide FindByStart(Point3D start)
        {
            foreach (var guide in _items)
            {
                if (guide.Count == 0)
                    continue;

                if (SamePoint(guide.Points.First(), start))
                    return guide;
            }

            return null;
        }

        public Guide FindByEnds(Point3D start, Point3D end)
        {
            foreach (var guide in _items)
            {
                if (guide.Count < 2)
                    continue;

                Point3D guideStart = guide.Points.First();
                Point3D guideEnd = guide.Points.Last();

                if (SamePoint(guideStart, start) && SamePoint(guideEnd, end))
                    return guide;
            }

            return null;
        }

        private bool SamePoint(Point3D first, Point3D second)
        {
            const double eps = 0.000001;

            return Math.Abs(first.X - second.X) < eps
                && Math.Abs(first.Y - second.Y) < eps
                && Math.Abs(first.Z - second.Z) < eps;
        }

        public List<List<Point3D>> ToPointLists()
        {
            return _items
                .Select(g => g.ToList())
                .ToList();
        }
    }
}
