using Mesh3D.Core.Meshes;
using Mesh3D.Input.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Vtk
{
    /* Parser + Mapper → готовый Mesh */
    public class VtkMeshReader : IMeshReader
    {
        private readonly VtkParser _parser;
        private readonly MeshMapper _mapper;

        public VtkMeshReader()
        {
            _parser = new VtkParser();
            _mapper = new MeshMapper();
        }

        public Mesh Read(string path)
        {
            VtkParsed parsed;

            parsed = _parser.Parse(path);
            return _mapper.Map(parsed);
        }
    }
}
