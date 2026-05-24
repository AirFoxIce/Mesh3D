using Mesh3D.Input.Vtk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input
{
    public interface ISceneInputLoader
    {
        SceneInput Load(
            string startPath,
            string finishPath,
            string bridgePath,
            string resultPath);

        SceneInput LoadFolder(string folderPath);
    }
}
