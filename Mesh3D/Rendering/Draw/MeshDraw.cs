using System.Collections.Generic;
using System.Drawing;
using Mesh3D.Rendering.Scene;
using Mesh3D.Rendering.View;

namespace Mesh3D.Rendering.Draw
{
    // Рисует сетки
    public static class MeshDraw
    {
        public static void Draw(
            Graphics g,
            List<DrawMesh> meshes,
            ViewState view,
            RenderStyle style)
        {
            foreach (var mesh in meshes)
            {
                Color color = GetColor(mesh, style);

                using (var pen = new Pen(color, style.MeshWidth))
                using (var brush = new SolidBrush(style.PointColor))
                {
                    DrawLines(g, mesh.Lines, pen, view);
                    DrawPoints(g, mesh.Points, brush, view, style.PointSize);
                }
            }
        }

        private static Color GetColor(
            DrawMesh mesh,
            RenderStyle style)
        {
            if (mesh.Kind == DrawMeshKind.Start)
                return style.StartMeshColor;

            if (mesh.Kind == DrawMeshKind.Finish)
                return style.FinishMeshColor;

            if (mesh.Kind == DrawMeshKind.Result)
                return style.ResultMeshColor;

            return style.FigureColor;
        }

        private static void DrawLines(
            Graphics g,
            List<DrawLine> lines,
            Pen pen,
            ViewState view)
        {
            foreach (var line in lines)
            {
                var start = Projector.ToScreen(line.Start, view);
                var end = Projector.ToScreen(line.End, view);

                g.DrawLine(pen, start.X, start.Y, end.X, end.Y);
            }
        }

        private static void DrawPoints(
            Graphics g,
            List<DrawPoint> points,
            Brush brush,
            ViewState view,
            int size)
        {
            foreach (var point in points)
            {
                var screen = Projector.ToScreen(point.Position, view);

                g.FillEllipse(
                    brush,
                    screen.X - size / 2,
                    screen.Y - size / 2,
                    size,
                    size);
            }
        }
    }
}