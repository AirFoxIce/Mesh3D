using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Input.Bridge
{
    public class BridgeGuideExtractor : IGuideExtractor
    {
        private readonly BridgeGraphBuilder _graphBuilder;
        private readonly BridgeBorderFinder _borderFinder;
        private readonly BridgePathFinder _pathFinder;
        private readonly BridgeGuideBuilder _guideBuilder;

        public BridgeGuideExtractor()
        {
            _graphBuilder = new BridgeGraphBuilder();
            _borderFinder = new BridgeBorderFinder();
            _pathFinder = new BridgePathFinder();
            _guideBuilder = new BridgeGuideBuilder();
        }

        public Guides Extract(
            Mesh start,
            Mesh finish,
            Mesh bridge)
        {
            List<int> startIds = _borderFinder.Find(start, bridge);
            List<int> finishIds = _borderFinder.Find(finish, bridge);

            ValidateBorders(startIds, finishIds);

            BridgeGraph graph = _graphBuilder.Build(bridge);

            return BuildGuides(
                graph,
                bridge,
                startIds,
                finishIds);
        }

        private void ValidateBorders(
            List<int> startIds,
            List<int> finishIds)
        {
            if (startIds.Count == 0)
                throw new InvalidOperationException(
                    "Не найдены точки bridge, совпадающие со стартовой сеткой.");

            if (finishIds.Count == 0)
                throw new InvalidOperationException(
                    "Не найдены точки bridge, совпадающие с финишной сеткой.");

            if (startIds.Count != finishIds.Count)
                throw new InvalidOperationException(
                    "Количество стартовых и финишных точек bridge не совпадает.");
        }

        private Guides BuildGuides(
            BridgeGraph graph,
            Mesh bridge,
            List<int> startIds,
            List<int> finishIds)
        {
            Guides guides = new Guides();

            HashSet<int> usedIds = new HashSet<int>();
            HashSet<int> availableFinishIds = new HashSet<int>(finishIds);

            int expectedPointCount = -1;

            foreach (int startId in startIds.OrderBy(id => id))
            {
                BridgePathResult pathResult = _pathFinder.Find(
                    graph,
                    bridge,
                    startId,
                    availableFinishIds,
                    usedIds);

                Guide guide = _guideBuilder.Build(
                    bridge,
                    pathResult.Path);

                ValidateGuidePointCount(
                    guide,
                    ref expectedPointCount);

                guides.Add(guide);

                MarkUsed(pathResult.Path, usedIds);
                availableFinishIds.Remove(pathResult.FinishId);
            }

            return guides;
        }

        private void ValidateGuidePointCount(
            Guide guide,
            ref int expectedPointCount)
        {
            int count = guide.Count;

            if (expectedPointCount == -1)
            {
                expectedPointCount = count;
                return;
            }

            if (count != expectedPointCount)
            {
                throw new InvalidOperationException(
                    "Направляющие bridge имеют разное количество точек.");
            }
        }

        private void MarkUsed(
            List<int> path,
            HashSet<int> usedIds)
        {
            foreach (int id in path)
                usedIds.Add(id);
        }
    }
}
