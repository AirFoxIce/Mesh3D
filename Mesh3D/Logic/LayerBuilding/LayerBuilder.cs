using Mesh3D.Core.Geometry;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.LayerBuilding
{
    public class LayerBuilder
    {
        private readonly LayerMeshBuilder _meshBuilder;

        public LayerBuilder()
        {
            _meshBuilder = new LayerMeshBuilder();
        }

        public List<Mesh> BuildAll(Mesh baseMesh, Guides guides)
        {
            if (baseMesh == null)
                throw new ArgumentNullException(nameof(baseMesh));

            if (guides == null)
                throw new ArgumentNullException(nameof(guides));

            var result = new List<Mesh>();

            var orderedVertices = GetOrderedVertices(baseMesh);
            var orderedGuides = GetOrderedGuides(guides);
            int pointCount = GetPointCount(orderedGuides);

            for (int layerIndex = 1; layerIndex < pointCount - 1; layerIndex++)
            {
                var points = GetLayerPoints(orderedVertices, orderedGuides, layerIndex);
                var mesh = _meshBuilder.Build(baseMesh, points);

                result.Add(mesh);
            }

            return result;
        }

        private List<Vertex> GetOrderedVertices(Mesh baseMesh)
        {
            return baseMesh
                .GetVertices()
                .OrderBy(v => v.Id)
                .ToList();
        }

        private List<Guide> GetOrderedGuides(Guides guides)
        {
            return guides.Items.ToList();
        }

        private int GetPointCount(List<Guide> orderedGuides)
        {
            return orderedGuides[0].Points.Count();
        }

        private Dictionary<int, Point3D> GetLayerPoints(
            List<Vertex> orderedVertices,
            List<Guide> orderedGuides,
            int layerIndex)
        {
            var result = new Dictionary<int, Point3D>();

            for (int i = 0; i < orderedVertices.Count; i++)
            {
                var vertex = orderedVertices[i];
                var guide = orderedGuides[i];
                var point = guide.Points.ElementAt(layerIndex);

                result[vertex.Id] = point;
            }

            return result;
        }
    }
}
