using System.Drawing;
using Mesh3D.Rendering.Input;
using Mesh3D.Rendering.Scene;
using Mesh3D.Rendering.View;

namespace Mesh3D.Rendering.Draw
{
    // Рисует всю сцену
    public class SceneDraw
    {
        public void Draw(
            Graphics g,
            DrawScene scene,
            RenderMode mode,
            ViewState view,
            RenderStyle style)
        {
            g.Clear(style.BackgroundColor);

            if (mode.ShowAxes)
                AxesDraw.Draw(g, view, style);

            FaceDraw.Draw(g, scene.Faces, view, style);
            MeshDraw.Draw(g, scene.Meshes, view, style);
            LineDraw.Draw(g, scene.Lines, view, style);
            GuideDraw.Draw(g, scene.Guides, view, style);
        }
    }
}