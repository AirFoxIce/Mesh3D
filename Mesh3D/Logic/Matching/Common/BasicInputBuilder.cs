using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Common
{
    public class BasicInputBuilder
    {
        private readonly FixedMatchBuilder matchBuilder = new FixedMatchBuilder();

        public BasicInput Build(
            Mesh sourceMesh,
            Mesh targetMesh,
            Guides guides)
        {
            if (sourceMesh == null)
                throw new ArgumentNullException(nameof(sourceMesh));

            if (targetMesh == null)
                throw new ArgumentNullException(nameof(targetMesh));

            var sourceVertices = sourceMesh.GetVertices();
            var targetVertices = targetMesh.GetVertices();

            var fixedMatches = matchBuilder.Build(
                sourceVertices,
                targetVertices,
                guides);

            return new BasicInput(
                sourceVertices,
                targetVertices,
                fixedMatches);
        }
    }
}
