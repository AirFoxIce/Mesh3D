using Mesh3D.Core.Figures;
using Mesh3D.Core.Meshes;
using Mesh3D.Logic.Indexing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace Mesh3D.Logic.FigureBuilding
{
    public class FigureBuilder
    {
        public Figure Build(List<Mesh> meshes)
        {
            if (meshes == null)
                throw new ArgumentNullException(nameof(meshes));

            if (meshes.Count < 2)
            {
                throw new ArgumentException(
                    "At least two meshes are required.",
                    nameof(meshes));
            }

            var globalMeshes = BuildMeshes(meshes);
            var shells = BuildShells(globalMeshes);

            return new Figure(globalMeshes, shells);
        }

        private List<Mesh> BuildMeshes(List<Mesh> meshes)
        {
            var result = new List<Mesh>();
            int count = meshes[0].GetVertices().Count;

            for (int i = 0; i < meshes.Count; i++)
            {
                var mesh = meshes[i];
                var map = BuildMap(mesh, i, count);
                var newMesh = MeshReindexer.Reindex(mesh, map);

                result.Add(newMesh);
            }

            return result;
        }

        private Dictionary<int, int> BuildMap(Mesh mesh, int layer, int count)
        {
            var result = new Dictionary<int, int>();
            int shift = layer * count;

            foreach (var vertex in mesh.GetVertices().OrderBy(v => v.Id))
            {
                result[vertex.Id] = shift + vertex.Id;
            }

            return result;
        }

        private List<List<Face>> BuildShells(List<Mesh> meshes)
        {
            var result = new List<List<Face>>();

            for (int i = 0; i < meshes.Count - 1; i++)
            {
                var current = meshes[i];
                var next = meshes[i + 1];
                var shell = BuildShell(current, next);

                result.Add(shell);
            }

            return result;
        }

        private List<Face> BuildShell(Mesh current, Mesh next)
        {
            var result = new List<Face>();

            var sides = current.GetOuterSides();

            int shift = current.GetVertices().Count;

            foreach (var side in sides)
            {
                int a1 = side.StartId;
                int a2 = side.EndId;

                int b1 = a1 + shift;
                int b2 = a2 + shift;

                var shellFace = new Face(new List<int> { a1, a2, b2, b1 });

                result.Add(shellFace);
            }

            return result;
        }
    }
}
