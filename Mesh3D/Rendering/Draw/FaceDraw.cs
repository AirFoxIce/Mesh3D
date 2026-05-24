using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Mesh3D.Rendering.Scene;
using Mesh3D.Rendering.View;

namespace Mesh3D.Rendering.Draw
{
    // Рисует грани
    public static class FaceDraw
    {
        public static void Draw(
            Graphics g,
            List<DrawFace> faces,
            ViewState view,
            RenderStyle style)
        {
            using (var brush = new SolidBrush(style.FaceColor))
            using (var pen = new Pen(style.FaceLineColor, style.FaceWidth))
            {
                foreach (var face in SortFaces(faces, view))
                {
                    DrawFace(g, face, brush, pen, view);
                }
            }
        }

        private static void DrawFace(
            Graphics g,
            DrawFace face,
            Brush brush,
            Pen pen,
            ViewState view)
        {
            var points = face.Points
                .Select(point => Projector.ToScreen(point, view))
                .Select(point => new Point(point.X, point.Y))
                .ToArray();

            if (points.Length < 3)
                return;

            g.FillPolygon(brush, points);
            g.DrawPolygon(pen, points);
        }

        private static List<DrawFace> SortFaces(
            List<DrawFace> faces,
            ViewState view)
        {
            return faces
                .OrderBy(face => face.Points.Average(point => Projector.GetDepth(point, view)))
                .ToList();
        }
    }
}