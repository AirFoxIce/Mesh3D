using Mesh3D.Core.Figures;
using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using Mesh3D.Input;
using Mesh3D.Input.Vtk;
using Mesh3D.Logic.GuideBuilding;
using Mesh3D.Logic.GuideBuilding.Common;
using Mesh3D.Logic.GuideBuilding.Direct;
using Mesh3D.Logic.GuideBuilding.Interpolation;
using Mesh3D.Logic.Indexing;
using Mesh3D.Logic.LayerBuilding;
using Mesh3D.Logic.Matching;
using Mesh3D.Logic.Matching.Assignment;
using Mesh3D.Logic.Matching.BruteForce;
using Mesh3D.Logic.Matching.Common;
using Mesh3D.Logic.Matching.Isomorphism;
using Mesh3D.Logic.Validation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mesh3D.Logic.FigureBuilding
{
    public class BuildRunner
    {
        private readonly BasicInputBuilder basicBuilder;
        private readonly GraphInputBuilder graphBuilder;
        private readonly GuideInputBuilder guideBuilder;
        private readonly LayerBuilder layerBuilder;
        private readonly FigureBuilder figureBuilder;
        private readonly FigureValidator validator;

        public BuildRunner()
        {
            basicBuilder = new BasicInputBuilder();
            graphBuilder = new GraphInputBuilder();
            guideBuilder = new GuideInputBuilder();
            layerBuilder = new LayerBuilder();
            figureBuilder = new FigureBuilder();
            validator = new FigureValidator();
        }

        public BuildResult Run(
            SceneInput input,
            MatchMode matchMode,
            GuideMode guideMode)
        {
            CheckInput(input);

            Dictionary<int, int> pairs = Match(
                input.StartMesh,
                input.FinishMesh,
                input.Guides,
                matchMode);

            Mesh finishMesh = AlignFinish(
                input.FinishMesh,
                pairs);

            Guides builtGuides = BuildGuides(
                input.StartMesh,
                finishMesh,
                input.Guides,
                guideMode);

            Guides allGuides = MergeGuides(
                input.StartMesh,
                input.Guides,
                builtGuides);

            CheckFigure(
                input.StartMesh,
                finishMesh,
                allGuides);

            List<Mesh> layers = layerBuilder.BuildAll(
                input.StartMesh,
                allGuides);

            List<Mesh> meshes = BuildMeshes(
                input.StartMesh,
                layers,
                finishMesh);

            Figure figure;

            figure = figureBuilder.Build(meshes);

            return new BuildResult(
                input.StartMesh,
                finishMesh,
                input.Guides,
                builtGuides,
                layers,
                figure,
                input.ResultMesh);
        }

        private void CheckInput(SceneInput input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            if (input.StartMesh == null)
                throw new ArgumentNullException(nameof(input.StartMesh));

            if (input.FinishMesh == null)
                throw new ArgumentNullException(nameof(input.FinishMesh));

            if (input.Guides == null)
                throw new ArgumentNullException(nameof(input.Guides));
        }

        private Dictionary<int, int> Match(
            Mesh startMesh,
            Mesh finishMesh,
            Guides guides,
            MatchMode mode)
        {
            if (mode == MatchMode.Brute)
                return MatchBrute(startMesh, finishMesh, guides);

            if (mode == MatchMode.Assignment)
                return MatchAssignment(startMesh, finishMesh, guides);

            if (mode == MatchMode.Isomorphism)
                return MatchIso(startMesh, finishMesh, guides);

            throw new ArgumentOutOfRangeException(nameof(mode));
        }

        private Dictionary<int, int> MatchBrute(
            Mesh startMesh,
            Mesh finishMesh,
            Guides guides)
        {
            BasicInput input = basicBuilder.Build(
                startMesh,
                finishMesh,
                guides);

            BruteMatcher matcher = new BruteMatcher();

            return matcher.Match(input);
        }

        private Dictionary<int, int> MatchAssignment(
            Mesh startMesh,
            Mesh finishMesh,
            Guides guides)
        {
            BasicInput input = basicBuilder.Build(
                startMesh,
                finishMesh,
                guides);

            AssignmentMatcher matcher = new AssignmentMatcher();

            return matcher.Match(input);
        }

        private Dictionary<int, int> MatchIso(
            Mesh startMesh,
            Mesh finishMesh,
            Guides guides)
        {
            GraphInput input = graphBuilder.Build(
                startMesh,
                finishMesh,
                guides);

            IsoMatcher matcher = new IsoMatcher();

            return matcher.Match(input);
        }

        private Mesh AlignFinish(
            Mesh finishMesh,
            Dictionary<int, int> pairs)
        {
            if (pairs == null)
                throw new InvalidOperationException("Сопоставление не найдено.");

            Dictionary<int, int> idMap = BuildIdMap(pairs);

            return MeshReindexer.Reindex(
                finishMesh,
                idMap);
        }

        private Dictionary<int, int> BuildIdMap(Dictionary<int, int> pairs)
        {
            Dictionary<int, int> result = new Dictionary<int, int>();

            foreach (KeyValuePair<int, int> pair in pairs)
            {
                int startId = pair.Key;
                int finishId = pair.Value;

                result[finishId] = startId;
            }

            return result;
        }

        private Guides BuildGuides(
            Mesh startMesh,
            Mesh finishMesh,
            Guides knownGuides,
            GuideMode mode)
        {
            GuideInput input = guideBuilder.Build(
                startMesh,
                finishMesh,
                knownGuides);

            if (mode == GuideMode.Direct)
                return new DirectGuide().Build(input);

            if (mode == GuideMode.Interpolation)
                return new InterpolationGuide().Build(input);

            throw new ArgumentOutOfRangeException(nameof(mode));
        }

        private void CheckFigure(
            Mesh startMesh,
            Mesh finishMesh,
            Guides guides)
        {
            ValidationResult result = validator.Validate(
                startMesh,
                finishMesh,
                guides);

            if (result.IsValid)
                return;

            throw new InvalidOperationException(
                string.Join("\n", result.Errors));
        }

        private List<Mesh> BuildMeshes(
            Mesh startMesh,
            List<Mesh> layers,
            Mesh finishMesh)
        {
            List<Mesh> result = new List<Mesh>();

            result.Add(startMesh);

            foreach (Mesh layer in layers)
                result.Add(layer);

            result.Add(finishMesh);

            return result;
        }

        private Guides MergeGuides(
            Mesh startMesh,
            Guides knownGuides,
            Guides builtGuides)
        {
            Guides result = new Guides();

            foreach (var vertex in startMesh.GetVertices().OrderBy(v => v.Id))
            {
                Guide guide = knownGuides.FindByStart(vertex.Point);

                if (guide == null)
                    guide = builtGuides.FindByStart(vertex.Point);

                if (guide == null)
                    throw new InvalidOperationException(
                        $"Guide for vertex {vertex.Id} was not found.");

                result.Add(guide.Clone());
            }

            return result;
        }
    }
}