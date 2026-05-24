using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgeGuideBuilder
    {
        public Guide Build(
            Mesh bridge,
            List<int> path)
        {
            Guide guide = new Guide();

            foreach (int id in path)
                guide.AddPoint(bridge.GetVertex(id).Point);

            return guide;
        }
    }
}
