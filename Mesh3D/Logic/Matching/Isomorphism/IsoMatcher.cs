using Mesh3D.Logic.Matching.Common;
using Mesh3D.Logic.Matching.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Isomorphism
{
    public class IsoMatcher : IMatchingAlgorithm<GraphInput>
    {
        public Dictionary<int, int> Match(GraphInput input)
        {
            var search = new IsoSearch();

            var mappings = search.FindAll(
                input.sourceNeighbors,
                input.targetNeighbors,
                input.fixedMatches.ToDictionary(x => x.Key, x => x.Value));

            if (mappings.Count == 0)
                return null;

            if (mappings.Count == 1)
                return mappings[0];

            var sourceById = input.sourceVertices.ToDictionary(v => v.Id);
            var targetById = input.targetVertices.ToDictionary(v => v.Id);

            var eval = new IsoEval();

            return eval.SelectBest(mappings, sourceById, targetById);
        }
    }
}
