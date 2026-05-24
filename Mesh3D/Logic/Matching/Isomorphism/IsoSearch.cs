using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Isomorphism
{
    public class IsoSearch
    {
        public List<Dictionary<int, int>> FindAll(
            Dictionary<int, HashSet<int>> sourceAdj,
            Dictionary<int, HashSet<int>> targetAdj,
            Dictionary<int, int> fixedMatches)
        {
            var results = new List<Dictionary<int, int>>();

            var mapping = new Dictionary<int, int>(fixedMatches);
            var usedTargets = new HashSet<int>(fixedMatches.Values);

            var candidateMap = BuildCandidates(sourceAdj, targetAdj, mapping);
            var order = BuildOrder(candidateMap, sourceAdj, mapping);

            Backtrack(0, order, mapping, usedTargets, candidateMap, sourceAdj, targetAdj, results);

            return results;
        }

        private Dictionary<int, List<int>> BuildCandidates(
            Dictionary<int, HashSet<int>> sourceAdj,
            Dictionary<int, HashSet<int>> targetAdj,
            Dictionary<int, int> fixedMatches)
        {
            var result = new Dictionary<int, List<int>>();

            foreach (var s in sourceAdj.Keys)
            {
                if (fixedMatches.ContainsKey(s))
                    continue;

                int degree = sourceAdj[s].Count;

                result[s] = targetAdj
                    .Where(t => t.Value.Count == degree)
                    .Select(t => t.Key)
                    .ToList();
            }

            return result;
        }

        private List<int> BuildOrder(
            Dictionary<int, List<int>> candidates,
            Dictionary<int, HashSet<int>> sourceAdj,
            Dictionary<int, int> fixedMatches)
        {
            return candidates.Keys
                .Where(k => !fixedMatches.ContainsKey(k))
                .OrderBy(k => candidates[k].Count)
                .ThenByDescending(k => sourceAdj[k].Count)
                .ToList();
        }

        private void Backtrack(
            int index,
            List<int> order,
            Dictionary<int, int> mapping,
            HashSet<int> usedTargets,
            Dictionary<int, List<int>> candidates,
            Dictionary<int, HashSet<int>> sourceAdj,
            Dictionary<int, HashSet<int>> targetAdj,
            List<Dictionary<int, int>> results)
        {
            if (index == order.Count)
            {
                results.Add(new Dictionary<int, int>(mapping));
                return;
            }

            int source = order[index];

            foreach (var target in candidates[source])
            {
                if (usedTargets.Contains(target))
                    continue;

                if (!IsConsistent(source, target, mapping, sourceAdj, targetAdj))
                    continue;

                mapping[source] = target;
                usedTargets.Add(target);

                Backtrack(index + 1, order, mapping, usedTargets, candidates, sourceAdj, targetAdj, results);

                mapping.Remove(source);
                usedTargets.Remove(target);
            }
        }

        private bool IsConsistent(
            int source,
            int target,
            Dictionary<int, int> mapping,
            Dictionary<int, HashSet<int>> sourceAdj,
            Dictionary<int, HashSet<int>> targetAdj)
        {
            foreach (var pair in mapping)
            {
                int s = pair.Key;
                int t = pair.Value;

                bool sConn = sourceAdj[source].Contains(s);
                bool tConn = targetAdj[target].Contains(t);

                if (sConn != tConn)
                    return false;
            }

            return true;
        }

    }
}