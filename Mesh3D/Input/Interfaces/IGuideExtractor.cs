using Mesh3D.Core;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input
{
    public interface IGuideExtractor
    {
        Guides Extract(Mesh start, Mesh finish, Mesh bridge);
    }
}
