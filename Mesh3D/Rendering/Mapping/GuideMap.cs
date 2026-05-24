using System.Collections.Generic;
using System.Linq;
using Mesh3D.Core.Guiding;
using Mesh3D.Rendering.Scene;

namespace Mesh3D.Rendering.Mapping
{
    public static class GuideMap
    {
        public static DrawGuide Map(Guide guide, bool isKnown)
        {
            return new DrawGuide(
                guide.ToList(),
                isKnown);
        }

        public static List<DrawGuide> Map(Guides guides, bool isKnown)
        {
            if (guides == null)
                return new List<DrawGuide>();

            return guides.Items
                .Select(guide => Map(guide, isKnown))
                .ToList();
        }
    }
}