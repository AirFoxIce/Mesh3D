using System.Collections.Generic;
using System.Drawing;
using Mesh3D.Rendering.Scene;
using Mesh3D.Rendering.View;

namespace Mesh3D.Rendering.Draw
{
    // Рисует отдельные линии сцены
    public static class LineDraw
    {
        public static void Draw(
            Graphics g,
            List<DrawLine> lines,
            ViewState view,
            RenderStyle style)
        {
            using (var pen = new Pen(style.FigureColor, style.MeshWidth))
            {
                foreach (var line in lines)
                {
                    Point start = Projector.ToScreen(line.Start, view);
                    Point end = Projector.ToScreen(line.End, view);

                    g.DrawLine(
                        pen,
                        start.X,
                        start.Y,
                        end.X,
                        end.Y);
                }
            }
        }
    }
}