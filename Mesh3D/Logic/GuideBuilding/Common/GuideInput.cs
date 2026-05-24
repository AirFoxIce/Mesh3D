using Mesh3D.Core.Geometry;
using Mesh3D.Core.Guiding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.GuideBuilding.Common
{
    public class GuideInput
    {
        public Dictionary<int, Point3D> SourcePoints { get; }
        public Dictionary<int, Point3D> TargetPoints { get; }
        public Guides KnownGuides { get; }

        public GuideInput(
            Dictionary<int, Point3D> sourcePoints,
            Dictionary<int, Point3D> targetPoints,
            Guides knownGuides)
        {
            SourcePoints = sourcePoints ?? throw new ArgumentNullException(nameof(sourcePoints));
            TargetPoints = targetPoints ?? throw new ArgumentNullException(nameof(targetPoints));
            KnownGuides = knownGuides ?? throw new ArgumentNullException(nameof(knownGuides));
        }
    }
}
