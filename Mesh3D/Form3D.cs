using Mesh3D.Core.Meshes;
using Mesh3D.Data;
using Mesh3D.Input;
using Mesh3D.Input.Bridge;
using Mesh3D.Input.Vtk;
using Mesh3D.Logic.FigureBuilding;
using Mesh3D.Logic.GuideBuilding;
using Mesh3D.Logic.Matching;
using Mesh3D.Rendering.Compose;
using Mesh3D.Rendering.Draw;
using Mesh3D.Rendering.Input;
using Mesh3D.Rendering.Scene;
using Mesh3D.Rendering.View;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Mesh3D
{
    public partial class Form3D : Form
    {
        private ViewState view;
        private RenderStyle style;

        private RenderInput input;
        private RenderMode mode;

        private SceneCompose compose;
        private SceneDraw draw;

        private SceneInput sceneInput;

        private ViewControl viewControl;

        private int lastMatchTime;

        // =========================
        // Запуск формы
        // =========================

        public Form3D()
        {
            InitializeComponent();

            InitRender();
            LoadInput();
            BuildScene(MatchMode.Isomorphism);

            ConnectEvents();

            Redraw();
        }

        // =========================
        // Инициализация
        // =========================

        private void InitRender()
        {
            style = RenderStyle.CreateDefault();

            view = ViewState.CreateDefault(
                pictureBox.Width,
                pictureBox.Height);

            viewControl = new ViewControl(view);

            mode = new RenderMode(FigureMode.Wire);

            compose = new SceneCompose();
            draw = new SceneDraw();

            SyncChecks();
        }

        private int currentExample = 1;

        private void LoadInput()
        {
            sceneInput = Example.Create(currentExample);
        }

        private void SetInput(SceneInput newInput)
        {
            sceneInput = newInput;

            BuildScene(MatchMode.Isomorphism);
            Redraw();
        }

        // =========================
        // Построение сцены
        // =========================

        private void BuildScene(MatchMode matchMode)
        {
            var runner = new BuildRunner();
            var watch = Stopwatch.StartNew();

            BuildResult result = runner.Run(
                sceneInput,
                matchMode,
                GuideMode.Interpolation);

            watch.Stop();

            lastMatchTime = (int)watch.ElapsedMilliseconds;

            input = new RenderInput(
                result.Figure,
                result.ResultMesh,
                result.StartMesh,
                result.FinishMesh,
                result.InputGuides,
                result.BuiltGuides);

            SetViewPivot();

            UpdateLayerText();
        }

        private void SetViewPivot()
        {
            if (input == null)
                return;

            Mesh mesh = input.ResultMesh;

            if (mesh == null)
                mesh = input.StartMesh;

            if (mesh == null)
                mesh = input.FinishMesh;

            if (mesh == null)
                return;

            var vertices = mesh.Vertices.ToList();

            if (vertices.Count == 0)
                return;

            double minX = vertices[0].Point.X;
            double minY = vertices[0].Point.Y;
            double minZ = vertices[0].Point.Z;

            double maxX = minX;
            double maxY = minY;
            double maxZ = minZ;

            foreach (var vertex in vertices)
            {
                var point = vertex.Point;

                if (point.X < minX) minX = point.X;
                if (point.Y < minY) minY = point.Y;
                if (point.Z < minZ) minZ = point.Z;

                if (point.X > maxX) maxX = point.X;
                if (point.Y > maxY) maxY = point.Y;
                if (point.Z > maxZ) maxZ = point.Z;
            }

            var center = new Mesh3D.Core.Geometry.Point3D(
                (minX + maxX) / 2,
                (minY + maxY) / 2,
                (minZ + maxZ) / 2);

            view.SetPivot(center);
        }

        private void Rebuild(MatchMode matchMode)
        {
            BuildScene(matchMode);
            UpdateLayerText();
            Redraw();
        }

        // =========================
        // Отрисовка
        // =========================

        private void Redraw()
        {
            if (input == null)
                return;

            if (pictureBox.Width <= 0 || pictureBox.Height <= 0)
                return;

            Bitmap bmp = new Bitmap(
                pictureBox.Width,
                pictureBox.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                DrawScene scene = compose.Compose(input, mode);

                draw.Draw(
                    g,
                    scene,
                    mode,
                    view,
                    style);
            }

            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();

            pictureBox.Image = bmp;
        }

        // =========================
        // Подключение событий
        // =========================

        private void ConnectEvents()
        {
            pictureBox.MouseDown += pictureBox_MouseDown;
            pictureBox.MouseMove += pictureBox_MouseMove;
            pictureBox.MouseUp += pictureBox_MouseUp;
            pictureBox.MouseWheel += pictureBox_MouseWheel;
            pictureBox.MouseEnter += pictureBox_MouseEnter;
            pictureBox.Resize += pictureBox_Resize;

            pictureBox.Focus();
        }

        // =========================
        // Мышь и управление видом
        // =========================

        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            viewControl.MouseDown(e);
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (viewControl.MouseMove(e))
                Redraw();
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            viewControl.MouseUp(e);
        }

        private void pictureBox_MouseWheel(object sender, MouseEventArgs e)
        {
            if (viewControl.MouseWheel(e))
                Redraw();
        }

        private void pictureBox_MouseEnter(object sender, EventArgs e)
        {
            viewControl.MouseEnter(pictureBox);
        }

        private void pictureBox_Resize(object sender, EventArgs e)
        {
            if (view == null || viewControl == null)
                return;

            if (viewControl.Resize(pictureBox.Width, pictureBox.Height))
                Redraw();
        }

        // =========================
        // Чекбоксы отображения
        // =========================

        private void checkBoxAxes_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowAxes = checkBoxAxes.Checked;
            Redraw();
        }

        private void checkBoxStartMesh_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowStart = checkBoxStartMesh.Checked;
            Redraw();
        }

        private void checkBoxFinishMesh_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowFinish = checkBoxFinishMesh.Checked;
            Redraw();
        }

        private void checkBoxFigure_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowFigure = checkBoxFigure.Checked;
            Redraw();
        }

        private void checkBoxSample_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowResult = checkBoxSample.Checked;
            Redraw();
        }

        private void checkBoxBuiltGuides_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowBuiltGuides = checkBoxBuiltGuides.Checked;
            Redraw();
        }

        private void checkBoxKnownGuides_CheckedChanged(object sender, EventArgs e)
        {
            mode.ShowKnownGuides = checkBoxKnownGuides.Checked;
            Redraw();
        }

        private void SyncChecks()
        {
            checkBoxAxes.Checked = mode.ShowAxes;

            checkBoxStartMesh.Checked = mode.ShowStart;
            checkBoxFinishMesh.Checked = mode.ShowFinish;

            checkBoxFigure.Checked = mode.ShowFigure;
            checkBoxSample.Checked = mode.ShowResult;

            checkBoxKnownGuides.Checked = mode.ShowKnownGuides;
            checkBoxBuiltGuides.Checked = mode.ShowBuiltGuides;
        }

        // =========================
        // Кнопки алгоритмов
        // =========================

        private void buttonBruteForce_Click(object sender, EventArgs e)
        {
            Rebuild(MatchMode.Brute);
        }

        private void buttonAssignment_Click(object sender, EventArgs e)
        {
            Rebuild(MatchMode.Assignment);
        }

        private void buttonIsomorphism_Click(object sender, EventArgs e)
        {
            Rebuild(MatchMode.Isomorphism);
        }

        // =========================
        // Кнопки режима фигуры
        // =========================

        private void buttonWire_Click(object sender, EventArgs e)
        {
            ShowFigure(FigureMode.Wire);
        }

        private void buttonShell_Click(object sender, EventArgs e)
        {
            ShowFigure(FigureMode.Shell);
        }

        private void buttonSection_Click(object sender, EventArgs e)
        {
            int fromLayer;
            int toLayer;

            GetSectionRange(out fromLayer, out toLayer);

            ShowSection(fromLayer, toLayer);
        }

        private void ShowFigure(FigureMode figureMode)
        {
            mode.SetFigureMode(figureMode);
            Redraw();
        }

        private void ShowSection(int fromLayer, int toLayer)
        {
            mode.SetSection(fromLayer, toLayer);
            Redraw();
        }

        // =========================
        // Сечение фигуры
        // =========================

        private void GetSectionRange(
            out int fromLayer,
            out int toLayer)
        {
            fromLayer = 0;
            toLayer = 1;

            if (input == null || input.Figure == null)
                return;

            int lastLayer = input.Figure.Meshes.Count - 1;

            if (lastLayer < 1)
            {
                fromLayer = 0;
                toLayer = 0;
                return;
            }

            int first;
            int second;

            bool hasFirst = int.TryParse(textBox1.Text, out first);
            bool hasSecond = int.TryParse(textBox2.Text, out second);

            if (!hasFirst || !hasSecond)
            {
                fromLayer = 0;
                toLayer = lastLayer;
                return;
            }

            if (first < 0 || second < 0 || first > lastLayer || second > lastLayer)
            {
                fromLayer = 0;
                toLayer = lastLayer;
                return;
            }

            if (first == second)
            {
                fromLayer = 0;
                toLayer = lastLayer;
                return;
            }

            if (first > second)
            {
                int buffer = first;
                first = second;
                second = buffer;
            }

            fromLayer = first;
            toLayer = second;
        }

        private void UpdateLayerText()
        {
            if (input == null || input.Figure == null)
                return;

            int count = input.Figure.Meshes.Count;

            labelCountMesh.Text = (count - 1).ToString();

            textBox1.Text = "0";

            if (count > 1)
                textBox2.Text = "1";
            else
                textBox2.Text = "0";
        }

        // =========================
        // Кнопки выбора входных данных
        // =========================

        private void buttonInputBase_Click(object sender, EventArgs e)
        {
            SceneInput newInput;

            newInput = Example.CreateNext(ref currentExample);

            SetInput(newInput);
        }

        private void buttonInputFiles_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Выберите папку с файлами start.vtk, finish.vtk, bridge.vtk, result.vtk";
                dialog.SelectedPath = GetDataPath();

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    var loader = new SceneInputLoader(
                        new VtkMeshReader(),
                        new BridgeGuideExtractor());

                    SceneInput newInput = loader.LoadFolder(dialog.SelectedPath);

                    SetInput(newInput);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка загрузки",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private string GetDataPath()
        {
            string appPath = Application.StartupPath;
            string dataPath = Path.Combine(appPath, "Data");

            if (Directory.Exists(dataPath))
                return dataPath;

            return appPath;
        }
    }
}