using Mesh3D.Core.Guiding;
using Mesh3D.Logic.GuideBuilding.Common;
using Mesh3D.Logic.GuideBuilding.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.GuideBuilding.Direct
{
    public class DirectGuide : IGuideAlgorithm<GuideInput>
    {
        public Guides Build(GuideInput input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            var result = new Guides();

            foreach (var id in input.SourcePoints.Keys.OrderBy(x => x))
            {
                var start = input.SourcePoints[id];
                var end = input.TargetPoints[id];

                var guide = new Guide();
                guide.AddPoint(start);
                guide.AddPoint(end);

                result.Add(guide);
            }

            return result;
        }
    }
}
