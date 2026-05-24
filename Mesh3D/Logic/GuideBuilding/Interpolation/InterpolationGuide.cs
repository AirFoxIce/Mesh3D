using Mesh3D.Core.Guiding;
using Mesh3D.Logic.GuideBuilding.Common;
using Mesh3D.Logic.GuideBuilding.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.GuideBuilding.Interpolation
{
    public class InterpolationGuide : IGuideAlgorithm<GuideInput>
    {
        public Guides Build(GuideInput input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            var result = new Guides();
            var knownPoints = input.KnownGuides.ToPointLists();

            foreach (var id in input.SourcePoints.Keys.OrderBy(x => x))
            {
                var start = input.SourcePoints[id];
                var end = input.TargetPoints[id];

                var knownGuide = input.KnownGuides.FindByEnds(start, end);

                var points = InterpolationKernel.Build(start, end, knownPoints);

                var guide = new Guide();

                foreach (var point in points)
                {
                    guide.AddPoint(point);
                }

                result.Add(guide);
            }

            return result;
        }
    }

}