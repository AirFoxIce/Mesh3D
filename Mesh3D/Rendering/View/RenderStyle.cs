using System.Drawing;

namespace Mesh3D.Rendering.View
{
    public class RenderStyle
    {
        // ===== ФОН =====
        // Цвет фона сцены
        public Color BackgroundColor { get; set; }

        // ===== СЕТКА СЦЕНЫ =====
        // Цвет сетки
        public Color GridColor { get; set; }

        // Толщина линий сетки
        public float GridWidth { get; set; }

        // Размер сетки
        public int GridSize { get; set; }

        // ===== ОСИ =====
        // Цвет осей
        public Color AxisColor { get; set; }

        // Толщина осей
        public float AxisWidth { get; set; }

        // Размер подписи осей
        public int AxisLabelSize { get; set; }

        // ===== СЕТКИ =====
        // Цвет стартовой сетки
        public Color StartMeshColor { get; set; }

        // Цвет финишной сетки
        public Color FinishMeshColor { get; set; }

        // Цвет результирующей сетки (ошибка / эталон)
        public Color ResultMeshColor { get; set; }

        // Цвет построенной фигуры
        public Color FigureColor { get; set; }

        // Толщина линий сетки
        public float MeshWidth { get; set; }

        // ===== ЛИНИИ =====
        public Color LineColor { get; set; }
        public float LineWidth { get; set; }

        // ===== ТОЧКИ =====
        public Color PointColor { get; set; }
        public int PointSize { get; set; }

        // ===== ОБОЛОЧКА =====
        public Color FaceColor { get; set; }
        public Color FaceLineColor { get; set; }
        public float FaceWidth { get; set; }

        // ===== НАПРАВЛЯЮЩИЕ =====
        public Color KnownGuideColor { get; set; }
        public Color BuiltGuideColor { get; set; }
        public float GuideWidth { get; set; }

        public static RenderStyle CreateDefault()
        {
            return new RenderStyle
            {
                // ===== ФОН =====
                BackgroundColor = Color.FromArgb(5, 5, 10),

                // ===== СЕТКА =====
                GridColor = Color.FromArgb(60, 40, 80),
                GridWidth = 1f,
                GridSize = 20,

                // ===== ОСИ =====
                AxisColor = Color.FromArgb(150, 100, 255),
                AxisWidth = 2f,
                AxisLabelSize = 10,

                // ===== СЕТКИ =====
                // старт — холодный синий
                StartMeshColor = Color.FromArgb(70, 140, 255),

                // финиш — зеленый
                FinishMeshColor = Color.FromArgb(80, 220, 140),

                // результат (ошибка) — красный
                ResultMeshColor = Color.FromArgb(220, 60, 60),

                // построенная фигура — фиолетовый
                FigureColor = Color.FromArgb(160, 60, 255),

                MeshWidth = 1f,

                // ===== ЛИНИИ =====
                LineColor = Color.FromArgb(160, 60, 255),
                LineWidth = 1f,

                // ===== ТОЧКИ =====
                PointColor = Color.FromArgb(230, 230, 240),
                PointSize = 5,

                // ===== ОБОЛОЧКА =====
                FaceColor = Color.FromArgb(60, 160, 60, 255),
                FaceLineColor = Color.FromArgb(160, 60, 255),
                FaceWidth = 1f,

                // ===== НАПРАВЛЯЮЩИЕ =====
                // известные — лаймовый
                KnownGuideColor = Color.FromArgb(180, 255, 120),

                // построенные — оранжевый
                BuiltGuideColor = Color.FromArgb(255, 150, 60),

                GuideWidth = 2f
            };
        }
    }
}