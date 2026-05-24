using Mesh3D.Core.Meshes;
using Mesh3D.Logic.Matching.Common;
using Mesh3D.Logic.Matching.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Assignment
{
    public class AssignmentMatcher : IMatchingAlgorithm<BasicInput>
    {
        public Dictionary<int, int> Match(BasicInput input)
        {
            var result = new Dictionary<int, int>(input.fixedMatches);

            var sourceList = GetFreeSource(input);
            var targetList = GetFreeTarget(input);

            if (sourceList.Count == 0)
                return result;

            if (sourceList.Count != targetList.Count)
                throw new InvalidOperationException("source and target counts must match");

            var costBuilder = new AssignmentCost();
            var cost = costBuilder.Build(sourceList, targetList, input);

            var solver = new AssignmentSolver();
            var match = solver.Solve(cost);

            for (int i = 0; i < match.Length; i++)
            {
                result[sourceList[i].Id] = targetList[match[i]].Id;
            }

            return result;
        }

        private List<Vertex> GetFreeSource(BasicInput input)
        {
            return input.sourceVertices
                .Where(x => !input.fixedMatches.ContainsKey(x.Id))
                .ToList();
        }

        private List<Vertex> GetFreeTarget(BasicInput input)
        {
            var used = new HashSet<int>(input.fixedMatches.Values);

            return input.targetVertices
                .Where(x => !used.Contains(x.Id))
                .ToList();
        }
    }
}
