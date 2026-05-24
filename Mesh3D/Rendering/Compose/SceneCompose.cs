using Mesh3D.Core.Figures;
using Mesh3D.Rendering.Input;
using Mesh3D.Rendering.Mapping;
using Mesh3D.Rendering.Scene;

namespace Mesh3D.Rendering.Compose
{
    // Собирает сцену для отрисовки
    public class SceneCompose
    {
        public DrawScene Compose(RenderInput input, RenderMode mode)
        {
            var scene = new DrawScene();

            AddMeshes(scene, input, mode);
            AddGuides(scene, input, mode);
            AddFigure(scene, input.Figure, mode);

            return scene;
        }

        private void AddMeshes(
            DrawScene scene,
            RenderInput input,
            RenderMode mode)
        {
            if (mode.ShowStart && input.StartMesh != null)
                scene.Meshes.Add(MeshMap.Map(input.StartMesh, DrawMeshKind.Start));

            if (mode.ShowFinish && input.FinishMesh != null)
                scene.Meshes.Add(MeshMap.Map(input.FinishMesh, DrawMeshKind.Finish));

            if (mode.ShowResult && input.ResultMesh != null)
                scene.Meshes.Add(MeshMap.Map(input.ResultMesh, DrawMeshKind.Result));
        }

        private void AddGuides(
            DrawScene scene,
            RenderInput input,
            RenderMode mode)
        {
            if (mode.ShowKnownGuides && input.InputGuides != null)
            {
                scene.Guides.AddRange(
                    GuideMap.Map(input.InputGuides, true));
            }

            if (mode.ShowBuiltGuides && input.BuiltGuides != null)
            {
                scene.Guides.AddRange(
                    GuideMap.Map(input.BuiltGuides, false));
            }
        }

        private void AddFigure(
            DrawScene scene,
            Figure figure,
            RenderMode mode)
        {
            if (figure == null)
                return;

            if (!mode.ShowFigure)
                return;

            if (mode.Mode == FigureMode.Wire)
            {
                scene.Meshes.AddRange(FigureMap.ToWire(figure));
                scene.Lines.AddRange(FigureMap.ToWireLines(figure));
                return;
            }

            if (mode.Mode == FigureMode.Shell)
            {
                scene.Faces.AddRange(FigureMap.ToShell(figure));
                return;
            }

            if (mode.FromLayer == null || mode.ToLayer == null)
                return;

            scene.Faces.AddRange(
                FigureMap.ToSection(
                    figure,
                    mode.FromLayer.Value,
                    mode.ToLayer.Value));
        }
    }
}