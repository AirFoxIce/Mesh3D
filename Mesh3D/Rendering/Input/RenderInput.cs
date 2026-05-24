using Mesh3D.Core.Figures;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;

namespace Mesh3D.Rendering.Input
{
    // Входные данные для рендера
    public class RenderInput
    {
        public Figure Figure { get; }

        public Mesh ResultMesh { get; }

        public Mesh StartMesh { get; }

        public Mesh FinishMesh { get; }

        public Guides InputGuides { get; }

        public Guides BuiltGuides { get; }

        public RenderInput(
            Figure figure,
            Mesh resultMesh,
            Mesh startMesh,
            Mesh finishMesh,
            Guides inputGuides,
            Guides builtGuides)
        {
            Figure = figure;
            ResultMesh = resultMesh;
            StartMesh = startMesh;
            FinishMesh = finishMesh;
            InputGuides = inputGuides;
            BuiltGuides = builtGuides;
        }
    }
}