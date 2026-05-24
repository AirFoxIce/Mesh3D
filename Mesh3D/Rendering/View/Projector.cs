using Mesh3D.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.View
{
    // Переводит 3D точку в экранную 2D точку
    public static class Projector
    {
        public static Point ToScreen(Point3D point, ViewState view)
        {
            var rotated = Rotate(point, view);

            int x = (int)(view.Center.X + rotated.X * view.Scale);
            int y = (int)(view.Center.Y - rotated.Y * view.Scale);

            return new Point(x, y);
        }

        public static float GetDepth(Point3D point, ViewState view)
        {
            return Rotate(point, view).Z;
        }

        private static RotatedPoint Rotate(Point3D point, ViewState view)
        {
            // 🔥 ВАЖНО: перенос в систему координат Pivot
            float x = (float)(point.X - view.Pivot.X);
            float y = (float)(point.Y - view.Pivot.Y);
            float z = (float)(point.Z - view.Pivot.Z);

            // Поворот вокруг Z
            float cosZ = (float)Math.Cos(view.AngleZ);
            float sinZ = (float)Math.Sin(view.AngleZ);

            float x1 = x * cosZ - y * sinZ;
            float y1 = x * sinZ + y * cosZ;
            float z1 = z;

            // Наклон по X
            float cosX = (float)Math.Cos(view.TiltX);
            float sinX = (float)Math.Sin(view.TiltX);

            float x2 = x1;
            float y2 = y1 * cosX - z1 * sinX;
            float z2 = y1 * sinX + z1 * cosX;

            return new RotatedPoint(x2, y2, z2);
        }
    }

    // Внутренняя точка после поворота
    public readonly struct RotatedPoint
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public RotatedPoint(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}
