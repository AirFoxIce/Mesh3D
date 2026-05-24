using System;
using System.Drawing;
using Mesh3D.Rendering.View;

namespace Mesh3D.Rendering.Draw
{
    public static class AxesDraw
    {
        public static void Draw(
            Graphics g,
            ViewState view,
            RenderStyle style)
        {
            int offset = 70;
            int axisLength = 60;

            int baseX = offset;
            int baseY = (int)g.VisibleClipBounds.Height - offset;

            using (var pen = new Pen(style.AxisColor, style.AxisWidth))
            {
                DrawAxis(g, pen, baseX, baseY, axisLength, 1, 0, 0, "X", view);
                DrawAxis(g, pen, baseX, baseY, axisLength, 0, 1, 0, "Y", view);
                DrawAxis(g, pen, baseX, baseY, axisLength, 0, 0, 1, "Z", view);
            }
        }

        private static void DrawAxis(
            Graphics g,
            Pen pen,
            int baseX,
            int baseY,
            int length,
            float x,
            float y,
            float z,
            string label,
            ViewState view)
        {
            Rotate(ref x, ref y, ref z, view);

            int endX = baseX + (int)(x * length);
            int endY = baseY - (int)(y * length);

            g.DrawLine(pen, baseX, baseY, endX, endY);

            using (var font = new Font("Arial", 10))
            using (var brush = new SolidBrush(pen.Color))
            {
                g.DrawString(
                    label,
                    font,
                    brush,
                    endX + 4,
                    endY - 4);
            }
        }

        private static void Rotate(
            ref float x,
            ref float y,
            ref float z,
            ViewState view)
        {
            float cosZ = (float)Math.Cos(view.AngleZ);
            float sinZ = (float)Math.Sin(view.AngleZ);

            float x1 = x * cosZ - y * sinZ;
            float y1 = x * sinZ + y * cosZ;
            float z1 = z;

            float cosX = (float)Math.Cos(view.TiltX);
            float sinX = (float)Math.Sin(view.TiltX);

            x = x1;
            y = y1 * cosX - z1 * sinX;
            z = y1 * sinX + z1 * cosX;
        }
    }
}