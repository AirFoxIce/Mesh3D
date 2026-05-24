using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Scene
{
    public enum DrawMeshKind
    {
        Start,
        Finish,
        Result,
        Figure
    }
    // Сетка для отрисовки
    public class DrawMesh
    {
        public List<DrawPoint> Points { get; }
        public List<DrawLine> Lines { get; }
        public List<DrawFace> Faces { get; }
        public DrawMeshKind Kind { get; }

        public DrawMesh(
            List<DrawPoint> points,
            List<DrawLine> lines,
            List<DrawFace> faces,
            DrawMeshKind kind)
        {
            Points = points;
            Lines = lines;
            Faces = faces;
            Kind = kind;
        }
    }
}
