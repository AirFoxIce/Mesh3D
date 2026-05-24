using Mesh3D.Core.Figures;
using Mesh3D.Core.Geometry;
using Mesh3D.Rendering.Input;
using Mesh3D.Rendering.Mapping;
using Mesh3D.Rendering.Scene;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.View
{
    // Состояние камеры
    public class ViewState
    {
        // Центр сцены на экране
        public ScreenPoint Center { get; private set; }

        // Масштаб
        public float Scale { get; private set; }

        // Поворот вокруг Z
        public float AngleZ { get; private set; }

        // Поворот вокруг Y
        public float AngleY { get; private set; }

        // Наклон по X
        public float TiltX { get; private set; }

        // Минимальный масштаб
        public float MinScale { get; }

        // Максимальный масштаб
        public float MaxScale { get; }

        // Скорость поворота
        public float RotationStep { get; }

        // 🔥 Центр поворота (ключевая штука)
        public Point3D Pivot { get; private set; }

        public ViewState(
            ScreenPoint center,
            float scale,
            float angleZ,
            float angleY,
            float tiltX,
            float minScale,
            float maxScale,
            float rotationStep)
        {
            Center = center;
            Scale = scale;
            AngleZ = angleZ;
            AngleY = angleY;
            TiltX = tiltX;
            MinScale = minScale;
            MaxScale = maxScale;
            RotationStep = rotationStep;

            // По умолчанию вращаемся вокруг (0,0,0)
            Pivot = new Point3D(0, 0, 0);
        }

        public static ViewState CreateDefault(int width, int height)
        {
            return new ViewState(
                new ScreenPoint(width / 2, height / 2),
                30f,
                -0.87f,
                0f,
                -2f,
                5f,
                300f,
                0.01f);
        }

        public void SetScaleAt(float scale, int mouseX, int mouseY)
        {
            float oldScale = Scale;
            float newScale = Clamp(scale, MinScale, MaxScale);

            if (oldScale == newScale)
                return;

            float factor = newScale / oldScale;

            Center = new ScreenPoint(
                (int)(mouseX - (mouseX - Center.X) * factor),
                (int)(mouseY - (mouseY - Center.Y) * factor));

            Scale = newScale;
        }

        public void Rotate(float dx, float dy)
        {
            AngleZ += dx * RotationStep;
            TiltX += dy * RotationStep;
        }

        public void Move(int dx, int dy)
        {
            Center = new ScreenPoint(
                Center.X + dx,
                Center.Y + dy);
        }

        public void SetCenter(int x, int y)
        {
            Center = new ScreenPoint(x, y);
        }

        // 🔥 Устанавливаем центр вращения
        public void SetPivot(Point3D pivot)
        {
            Pivot = pivot;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
