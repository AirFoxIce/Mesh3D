using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input
{
    /* Читает файл → возвращает Mesh */
    public interface IMeshReader
    {
        Mesh Read(string path);
    }
}
