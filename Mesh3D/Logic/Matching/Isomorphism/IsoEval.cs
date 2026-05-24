using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Isomorphism
{
    public class IsoEval
    {
        public Dictionary<int, int> SelectBest(
            List<Dictionary<int, int>> mappings,
            Dictionary<int, Vertex> sourceById,
            Dictionary<int, Vertex> targetById)
        {
            double bestCost = double.MaxValue;
            Dictionary<int, int> best = null;

            foreach (var map in mappings)
            {
                double cost = CalcCost(map, sourceById, targetById);

                if (cost < bestCost)
                {
                    bestCost = cost;
                    best = map;
                }
            }

            return best;
        }

        private double CalcCost(
            Dictionary<int, int> map,
            Dictionary<int, Vertex> source,
            Dictionary<int, Vertex> target)
        {
            double sum = 0;

            foreach (var pair in map)
            {
                var s = source[pair.Key];
                var t = target[pair.Value];

                sum += s.Point.DistanceSquaredTo(t.Point);
            }

            return sum;
        }
    }
}
