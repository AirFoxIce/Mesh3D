using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Core.Figures
{
    public class Figure
    {
        private readonly List<Mesh> _meshes;
        private readonly List<List<Face>> _shells;

        public IReadOnlyList<Mesh> Meshes => _meshes;
        public IReadOnlyList<List<Face>> Shells => _shells;

        public int Count => _meshes.Count;

        public Mesh First => _meshes[0];
        public Mesh Last => _meshes[_meshes.Count - 1];

        public Figure(List<Mesh> meshes, List<List<Face>> shells)
        {
            if (meshes == null)
                throw new ArgumentNullException(nameof(meshes));

            if (shells == null)
                throw new ArgumentNullException(nameof(shells));

            if (meshes.Count < 2)
                throw new ArgumentException("Figure must contain at least two meshes.", nameof(meshes));

            if (shells.Count != meshes.Count - 1)
            {
                throw new ArgumentException(
                    "Shell count must be one less than mesh count.",
                    nameof(shells));
            }

            _meshes = meshes;
            _shells = shells;
        }

        public Mesh GetMesh(int index)
        {
            return _meshes[index];
        }

        public List<Face> GetShell(int index)
        {
            return _shells[index];
        }
    }
}
