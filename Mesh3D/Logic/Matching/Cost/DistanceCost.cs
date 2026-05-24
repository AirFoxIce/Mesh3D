using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Assignment
{
    public class DistanceCost : ICostStrategy
    {
        public double Calc(Vertex source, Vertex target)
        {
            return source.Point.DistanceSquaredTo(target.Point);
        }
    }
}
