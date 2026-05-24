using Mesh3D.Core.Geometry;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using Mesh3D.Input.Vtk;
using System;

namespace Mesh3D.Data
{
    public static class Example
    {
        public static int Count
        {
            get { return 4; }
        }

        public static SceneInput CreateNext(ref int number)
        {
            number++;

            if (number > Count)
                number = 1;

            return Create(number);
        }

        public static SceneInput Create(int number)
        {
            switch (number)
            {
                case 1:
                    return CreateRoundHourglass();

                case 2:
                    return CreateSquareHourglass8();

                case 3:
                    return CreateSquareHourglass4();

                case 4:
                    return CreateRoundHourglassFull();

                default:
                    throw new ArgumentException("Неизвестный номер примера часов.");
            }
        }

        // Пример 1:
        // Песочные часы с округлыми основаниями.
        // В каждой сетке 36 точек.
        // Три направляющие по оболочке.
        private static SceneInput CreateRoundHourglass()
        {
            Mesh start;
            Mesh finish;
            Guides guides;

            int rings;
            int sectors;
            int guidePoints;

            rings = 4;
            sectors = 9;
            guidePoints = 13;

            start = CreateRoundGrid(rings, sectors, 2.6, 0.0, 0.0);
            finish = CreateRoundGrid(rings, sectors, 2.6, 5.0, 0.0);

            guides = new Guides();

            AddHourglassGuide(
                guides,
                start.GetVertex(GetRoundId(sectors, rings - 1, 0)).Point,
                finish.GetVertex(GetRoundId(sectors, rings - 1, 0)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetRoundId(sectors, rings - 1, 3)).Point,
                finish.GetVertex(GetRoundId(sectors, rings - 1, 3)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetRoundId(sectors, rings - 1, 6)).Point,
                finish.GetVertex(GetRoundId(sectors, rings - 1, 6)).Point,
                guidePoints,
                0.65);

            return new SceneInput(start, finish, guides, finish);
        }

        // Пример 2:
        // Песочные часы с квадратными основаниями.
        // В каждой сетке 36 точек.
        // 8 направляющих:
        // 4 угловые кривые внутрь,
        // 4 середины сторон прямые.
        private static SceneInput CreateSquareHourglass8()
        {
            Mesh start;
            Mesh finish;
            Guides guides;

            int rows;
            int cols;
            int guidePoints;

            rows = 6;
            cols = 6;
            guidePoints = 13;

            start = CreateSquareGrid(rows, cols, 4.5, 0.0);
            finish = CreateSquareGrid(rows, cols, 4.5, 5.0);

            guides = new Guides();

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, 0, 0)).Point,
                finish.GetVertex(GetId(cols, 0, 0)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, 0, cols - 1)).Point,
                finish.GetVertex(GetId(cols, 0, cols - 1)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, rows - 1, cols - 1)).Point,
                finish.GetVertex(GetId(cols, rows - 1, cols - 1)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, rows - 1, 0)).Point,
                finish.GetVertex(GetId(cols, rows - 1, 0)).Point,
                guidePoints,
                0.65);

            AddStraightGuide(
                guides,
                start.GetVertex(GetId(cols, 0, cols / 2)).Point,
                finish.GetVertex(GetId(cols, 0, cols / 2)).Point,
                guidePoints);

            AddStraightGuide(
                guides,
                start.GetVertex(GetId(cols, rows / 2, cols - 1)).Point,
                finish.GetVertex(GetId(cols, rows / 2, cols - 1)).Point,
                guidePoints);

            AddStraightGuide(
                guides,
                start.GetVertex(GetId(cols, rows - 1, cols / 2)).Point,
                finish.GetVertex(GetId(cols, rows - 1, cols / 2)).Point,
                guidePoints);

            AddStraightGuide(
                guides,
                start.GetVertex(GetId(cols, rows / 2, 0)).Point,
                finish.GetVertex(GetId(cols, rows / 2, 0)).Point,
                guidePoints);

            return new SceneInput(start, finish, guides, finish);
        }

        // Пример 3:
        // Песочные часы с квадратными основаниями.
        // Только 4 направляющие по углам.
        private static SceneInput CreateSquareHourglass4()
        {
            Mesh start;
            Mesh finish;
            Guides guides;

            int rows;
            int cols;
            int guidePoints;

            rows = 6;
            cols = 6;
            guidePoints = 13;

            start = CreateSquareGrid(rows, cols, 4.5, 0.0);
            finish = CreateSquareGrid(rows, cols, 4.5, 5.0);

            guides = new Guides();

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, 0, 0)).Point,
                finish.GetVertex(GetId(cols, 0, 0)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, 0, cols - 1)).Point,
                finish.GetVertex(GetId(cols, 0, cols - 1)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, rows - 1, cols - 1)).Point,
                finish.GetVertex(GetId(cols, rows - 1, cols - 1)).Point,
                guidePoints,
                0.65);

            AddHourglassGuide(
                guides,
                start.GetVertex(GetId(cols, rows - 1, 0)).Point,
                finish.GetVertex(GetId(cols, rows - 1, 0)).Point,
                guidePoints,
                0.65);

            return new SceneInput(start, finish, guides, finish);
        }

        // Пример 4:
        // Песочные часы с округлыми основаниями.
        // В каждой сетке 36 точек.
        // 9 направляющих по всей оболочке.
        private static SceneInput CreateRoundHourglassFull()
        {
            Mesh start;
            Mesh finish;
            Guides guides;

            int rings;
            int sectors;
            int guidePoints;
            int sector;

            rings = 4;
            sectors = 9;
            guidePoints = 13;

            start = CreateRoundGrid(rings, sectors, 2.6, 0.0, 0.0);
            finish = CreateRoundGrid(rings, sectors, 2.6, 5.0, 0.0);

            guides = new Guides();

            for (sector = 0; sector < sectors; sector++)
            {
                AddHourglassGuide(
                    guides,
                    start.GetVertex(GetRoundId(sectors, rings - 1, sector)).Point,
                    finish.GetVertex(GetRoundId(sectors, rings - 1, sector)).Point,
                    guidePoints,
                    0.65);
            }

            return new SceneInput(start, finish, guides, finish);
        }

        private static Mesh CreateSquareGrid(
            int rows,
            int cols,
            double size,
            double z)
        {
            Mesh mesh;
            int row;
            int col;

            double stepX;
            double stepY;
            double startX;
            double startY;

            mesh = new Mesh();

            stepX = size / (cols - 1);
            stepY = size / (rows - 1);

            startX = -size / 2.0;
            startY = -size / 2.0;

            for (row = 0; row < rows; row++)
            {
                for (col = 0; col < cols; col++)
                {
                    double x;
                    double y;

                    x = startX + col * stepX;
                    y = startY + row * stepY;

                    mesh.AddVertex(
                        new Vertex(
                            GetId(cols, row, col),
                            new Point3D(x, y, z)));
                }
            }

            for (row = 0; row < rows - 1; row++)
            {
                for (col = 0; col < cols - 1; col++)
                {
                    mesh.AddFace(new Face(new[]
                    {
                        GetId(cols, row, col),
                        GetId(cols, row, col + 1),
                        GetId(cols, row + 1, col + 1),
                        GetId(cols, row + 1, col)
                    }));
                }
            }

            return mesh;
        }

        private static Mesh CreateRoundGrid(
            int rings,
            int sectors,
            double radius,
            double z,
            double angleDeg)
        {
            Mesh mesh;
            int ring;
            int sector;
            double angleOffset;

            mesh = new Mesh();

            angleOffset = angleDeg * Math.PI / 180.0;

            for (ring = 0; ring < rings; ring++)
            {
                double r;

                r = radius * (ring + 1) / rings;

                for (sector = 0; sector < sectors; sector++)
                {
                    double angle;
                    double x;
                    double y;

                    angle = 2.0 * Math.PI * sector / sectors + angleOffset;

                    x = r * Math.Cos(angle);
                    y = r * Math.Sin(angle);

                    mesh.AddVertex(
                        new Vertex(
                            GetRoundId(sectors, ring, sector),
                            new Point3D(x, y, z)));
                }
            }

            for (ring = 0; ring < rings - 1; ring++)
            {
                for (sector = 0; sector < sectors; sector++)
                {
                    int next;

                    next = (sector + 1) % sectors;

                    mesh.AddFace(new Face(new[]
                    {
                        GetRoundId(sectors, ring, sector),
                        GetRoundId(sectors, ring, next),
                        GetRoundId(sectors, ring + 1, next),
                        GetRoundId(sectors, ring + 1, sector)
                    }));
                }
            }

            return mesh;
        }

        private static void AddHourglassGuide(
            Guides guides,
            Point3D start,
            Point3D finish,
            int count,
            double inward)
        {
            Guide guide;
            int i;

            guide = new Guide();

            for (i = 0; i < count; i++)
            {
                double t;
                double k;
                double x;
                double y;
                double z;

                t = count == 1 ? 0.0 : (double)i / (count - 1);

                // В середине направляющая ближе к центру.
                k = 1.0 - inward * Math.Sin(Math.PI * t);

                x = Lerp(start.X, finish.X, t) * k;
                y = Lerp(start.Y, finish.Y, t) * k;
                z = Lerp(start.Z, finish.Z, t);

                guide.AddPoint(new Point3D(x, y, z));
            }

            guides.Add(guide);
        }

        private static void AddStraightGuide(
            Guides guides,
            Point3D start,
            Point3D finish,
            int count)
        {
            Guide guide;
            int i;

            guide = new Guide();

            for (i = 0; i < count; i++)
            {
                double t;
                double x;
                double y;
                double z;

                t = count == 1 ? 0.0 : (double)i / (count - 1);

                x = Lerp(start.X, finish.X, t);
                y = Lerp(start.Y, finish.Y, t);
                z = Lerp(start.Z, finish.Z, t);

                guide.AddPoint(new Point3D(x, y, z));
            }

            guides.Add(guide);
        }

        private static double Lerp(double a, double b, double t)
        {
            return a + (b - a) * t;
        }

        private static int GetId(int cols, int row, int col)
        {
            return row * cols + col;
        }

        private static int GetRoundId(int sectors, int ring, int sector)
        {
            return ring * sectors + sector;
        }
    }
}