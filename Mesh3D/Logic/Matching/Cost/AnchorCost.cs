using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Assignment
{
    public class AnchorCost : ICostStrategy
    {
        private readonly Dictionary<int, int> _fixed;
        private readonly Dictionary<int, Vertex> _sourceMap;
        private readonly Dictionary<int, Vertex> _targetMap;

        public AnchorCost(
            Dictionary<int, int> fixedMap,
            Dictionary<int, Vertex> sourceMap,
            Dictionary<int, Vertex> targetMap)
        {
            _fixed = fixedMap;
            _sourceMap = sourceMap;
            _targetMap = targetMap;
        }

        public double Calc(Vertex source, Vertex target)
        {
            double sum = 0;

            foreach (var pair in _fixed)
            {
                var fixedSource = _sourceMap[pair.Key];
                var fixedTarget = _targetMap[pair.Value];

                double sourceDist = source.Point.DistanceSquaredTo(fixedSource.Point);
                double targetDist = target.Point.DistanceSquaredTo(fixedTarget.Point);

                double diff = sourceDist - targetDist;
                sum += diff * diff;
            }

            return sum;
        }
    }
}
