using Mesh3D.Core.Guiding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.GuideBuilding.Interfaces
{
    public interface IGuideAlgorithm<TInput>
    {
        Guides Build(TInput input);
    }
}
