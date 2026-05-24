using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Rendering.Scene
{
    // Полная сцена для отрисовки
    public class DrawScene
    {
        public List<DrawMesh> Meshes { get; } = new List<DrawMesh>();
        public List<DrawLine> Lines { get; } = new List<DrawLine>();
        public List<DrawFace> Faces { get; } = new List<DrawFace>();
        public List<DrawGuide> Guides { get; } = new List<DrawGuide>();
    }
}
