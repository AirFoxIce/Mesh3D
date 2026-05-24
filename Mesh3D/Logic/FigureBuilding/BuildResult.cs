using Mesh3D.Core.Figures;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.FigureBuilding
{
    public class BuildResult
    {
        public Mesh StartMesh { get; }
        public Mesh FinishMesh { get; }
        public Guides InputGuides { get; }
        public Guides BuiltGuides { get; }
        public List<Mesh> Layers { get; }
        public Figure Figure { get; }
        public Mesh ResultMesh { get; }

        public BuildResult(
            Mesh startMesh,
            Mesh finishMesh,
            Guides inputGuides,
            Guides builtGuides,
            List<Mesh> layers,
            Figure figure,
            Mesh resultMesh)
        {
            StartMesh = startMesh;
            FinishMesh = finishMesh;
            InputGuides = inputGuides;
            BuiltGuides = builtGuides;
            Layers = layers;
            Figure = figure;
            ResultMesh = resultMesh;
        }
    }
}
