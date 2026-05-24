using System.Collections.Generic;
using System.Drawing;
using Mesh3D.Rendering.Scene;
using Mesh3D.Rendering.View;

namespace Mesh3D.Rendering.Draw
{
    // Рисует направляющие
    public static class GuideDraw
    {
        public static void Draw(
            Graphics g,
            List<DrawGuide> guides,
            ViewState view,
            RenderStyle style)
        {
            foreach (var guide in guides)
            {
                DrawGuide(g, guide, view, style);
            }
        }

        private static void DrawGuide(
            Graphics g,
            DrawGuide guide,
            ViewState view,
            RenderStyle style)
        {
            var color = guide.IsKnown
                ? style.KnownGuideColor
                : style.BuiltGuideColor;

            using (var pen = new Pen(color, style.GuideWidth))
            {
                for (int i = 0; i < guide.Points.Count - 1; i++)
                {
                    var start = Projector.ToScreen(guide.Points[i], view);
                    var end = Projector.ToScreen(guide.Points[i + 1], view);

                    g.DrawLine(pen, start.X, start.Y, end.X, end.Y);
                }
            }
        }
    }
}