using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgeGraph
    {
        private readonly Dictionary<int, HashSet<int>> _neighbors;

        public BridgeGraph()
        {
            _neighbors = new Dictionary<int, HashSet<int>>();
        }

        public void AddVertex(int id)
        {
            if (!_neighbors.ContainsKey(id))
                _neighbors[id] = new HashSet<int>();
        }

        public void AddEdge(int firstId, int secondId)
        {
            AddVertex(firstId);
            AddVertex(secondId);

            _neighbors[firstId].Add(secondId);
            _neighbors[secondId].Add(firstId);
        }

        public List<int> GetNeighbors(int id)
        {
            if (!_neighbors.ContainsKey(id))
                return new List<int>();

            return _neighbors[id].ToList();
        }
    }
}
