using Mesh3D.Logic.Matching.Assignment;
using Mesh3D.Logic.Matching.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Cost
{
    public class CostFactory
    {
        public ICostStrategy Build(BasicInput input)
        {
            // Если якорных пар нет, используем простую геометрическую стоимость.
            if (input.fixedMatches.Count == 0)
                return new DistanceCost();

            // Собираем быстрый доступ к вершинам первой плоскости по Id.
            var sourceMap = input.sourceVertices.ToDictionary(x => x.Id);

            // Собираем быстрый доступ к вершинам второй плоскости по Id.
            var targetMap = input.targetVertices.ToDictionary(x => x.Id);

            // Если якоря есть, используем стоимость относительно якорных пар.
            return new AnchorCost(input.fixedMatches, sourceMap, targetMap);
        }
    }
}
