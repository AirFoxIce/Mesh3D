using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Interfaces
{
    public interface IMatchingAlgorithm<TInput>
    {
        Dictionary<int, int> Match(TInput input);
    }
}
