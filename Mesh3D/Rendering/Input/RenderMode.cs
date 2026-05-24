namespace Mesh3D.Rendering.Input
{
    // Режим и флаги отображения
    public class RenderMode
    {
        public FigureMode Mode { get; private set; }

        public int? FromLayer { get; private set; }
        public int? ToLayer { get; private set; }

        public bool ShowGrid { get; set; } = true;
        public bool ShowAxes { get; set; } = true;

        public bool ShowStart { get; set; } = false;
        public bool ShowFinish { get; set; } = false;

        public bool ShowKnownGuides { get; set; } = false;
        public bool ShowBuiltGuides { get; set; } = false;

        public bool ShowFigure { get; set; } = true;
        public bool ShowResult { get; set; } = false;

        public RenderMode(FigureMode mode)
        {
            Mode = mode;
        }

        public void SetFigureMode(FigureMode mode)
        {
            Mode = mode;
            FromLayer = null;
            ToLayer = null;
        }

        public void SetSection(int fromLayer, int toLayer)
        {
            Mode = FigureMode.Section;
            FromLayer = fromLayer;
            ToLayer = toLayer;
        }
    }
}