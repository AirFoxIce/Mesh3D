using Mesh3D.Core.Geometry;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgePathFinder
    {
        private const double UsedPenalty = 100.0;

        public BridgePathResult Find(
            BridgeGraph graph,
            Mesh bridge,
            int startId,
            HashSet<int> finishIds,
            HashSet<int> usedIds)
        {
            Dictionary<int, double> distances = new Dictionary<int, double>();
            Dictionary<int, int> previous = new Dictionary<int, int>();
            HashSet<int> visited = new HashSet<int>();

            distances[startId] = 0.0;

            while (true)
            {
                int currentId = FindBestOpen(distances, visited);

                if (currentId == -1)
                    break;

                if (finishIds.Contains(currentId))
                {
                    List<int> path = RestorePath(
                        previous,
                        startId,
                        currentId);

                    return new BridgePathResult(path, currentId);
                }

                visited.Add(currentId);

                foreach (int nextId in graph.GetNeighbors(currentId))
                {
                    if (visited.Contains(nextId))
                        continue;

                    double newDistance =
                        distances[currentId]
                        + GetEdgeCost(bridge, currentId, nextId, usedIds);

                    if (!distances.ContainsKey(nextId) ||
                        newDistance < distances[nextId])
                    {
                        distances[nextId] = newDistance;
                        previous[nextId] = currentId;
                    }
                }
            }

            throw new InvalidOperationException(
                "Не удалось найти путь от стартовой границы к финишной.");
        }

        private int FindBestOpen(
            Dictionary<int, double> distances,
            HashSet<int> visited)
        {
            int bestId = -1;
            double bestDistance = double.MaxValue;

            foreach (KeyValuePair<int, double> item in distances)
            {
                if (visited.Contains(item.Key))
                    continue;

                if (item.Value < bestDistance)
                {
                    bestDistance = item.Value;
                    bestId = item.Key;
                }
            }

            return bestId;
        }

        private double GetEdgeCost(
            Mesh bridge,
            int firstId,
            int secondId,
            HashSet<int> usedIds)
        {
            Point3D first = bridge.GetVertex(firstId).Point;
            Point3D second = bridge.GetVertex(secondId).Point;

            double cost = Distance(first, second);

            if (usedIds.Contains(secondId))
                cost += UsedPenalty;

            return cost;
        }

        private double Distance(
            Point3D first,
            Point3D second)
        {
            double dx = first.X - second.X;
            double dy = first.Y - second.Y;
            double dz = first.Z - second.Z;

            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        private List<int> RestorePath(
            Dictionary<int, int> previous,
            int startId,
            int finishId)
        {
            List<int> path = new List<int>();
            int currentId = finishId;

            path.Add(currentId);

            while (currentId != startId)
            {
                if (!previous.ContainsKey(currentId))
                    throw new InvalidOperationException("Путь повреждён.");

                currentId = previous[currentId];
                path.Add(currentId);
            }

            path.Reverse();

            return path;
        }
    }
}
