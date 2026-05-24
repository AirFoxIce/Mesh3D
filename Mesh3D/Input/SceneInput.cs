using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Vtk
{
    public class SceneInput
    {
        public Mesh StartMesh { get; }

        public Mesh FinishMesh { get; }

        public Guides Guides { get; }

        public Mesh ResultMesh { get; }

        public SceneInput(
            Mesh startMesh,
            Mesh finishMesh,
            Guides guides,
            Mesh resultMesh)
        {
            if (startMesh == null)
                throw new ArgumentNullException(nameof(startMesh));

            if (finishMesh == null)
                throw new ArgumentNullException(nameof(finishMesh));

            if (guides == null)
                throw new ArgumentNullException(nameof(guides));

            if (resultMesh == null)
                throw new ArgumentNullException(nameof(resultMesh));

            StartMesh = startMesh;
            FinishMesh = finishMesh;
            Guides = guides;
            ResultMesh = resultMesh;
        }
    }
}
