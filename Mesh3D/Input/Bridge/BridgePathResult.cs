using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgePathResult
    {
        public List<int> Path { get; }
        public int FinishId { get; }

        public BridgePathResult(
            List<int> path,
            int finishId)
        {
            Path = path;
            FinishId = finishId;
        }
    }
}
