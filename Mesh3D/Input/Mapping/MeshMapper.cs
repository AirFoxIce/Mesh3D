using Mesh3D.Core;
using Mesh3D.Core.Meshes;
using Mesh3D.Input.Vtk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Mapping
{
    /* Points + Cells → Vertex + Edge (Mesh) */
    public class MeshMapper
    {
        public Mesh Map(VtkParsed parsed)
        {
            Mesh mesh;
            int i;

            if (parsed == null)
                throw new ArgumentNullException(nameof(parsed));

            if (parsed.Points.Count == 0)
                throw new InvalidOperationException("В файле нет точек.");

            mesh = new Mesh();

            for (i = 0; i < parsed.Points.Count; i++)
                mesh.AddVertex(new Vertex(i, parsed.Points[i]));

            for (i = 0; i < parsed.Cells.Count; i++)
                AddFace(mesh, parsed.Cells[i]);

            return mesh;
        }

        private void AddFace(Mesh mesh, int[] ids)
        {
            if (ids == null || ids.Length < 2)
                return;

            mesh.AddFace(new Face(ids));
        }
    }
}
