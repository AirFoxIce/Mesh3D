using Mesh3D.Core.Meshes;
using Mesh3D.Logic.Matching.Assignment;
using Mesh3D.Logic.Matching.Common;
using Mesh3D.Logic.Matching.Cost;
using Mesh3D.Logic.Matching.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.BruteForce
{
    public class BruteMatcher : IMatchingAlgorithm<BasicInput>
    {
        // Список свободных вершин первой плоскости, которые ещё нужно сопоставить.
        private List<Vertex> _freeSource;

        // Список свободных вершин второй плоскости, доступных для сопоставления.
        private List<Vertex> _freeTarget;

        // Текущее частичное сопоставление во время рекурсии.
        private Dictionary<int, int> _currentMap;

        // Лучшее найденное сопоставление.
        private Dictionary<int, int> _bestMap;

        // Набор уже занятых target-вершин, чтобы не нарушать биекцию.
        private HashSet<int> _usedTargets;

        // Лучшая найденная стоимость.
        private double _bestCost;

        // Выбранная стратегия вычисления стоимости пары.
        private ICostStrategy _costStrategy;

        public Dictionary<int, int> Match(BasicInput input)
        {
            // Подготавливаем внутреннее состояние алгоритма.
            Prepare(input);

            // Запускаем перебор с нулевого уровня и нулевой накопленной стоимостью.
            TryMatch(0, 0);

            // Возвращаем лучшее найденное сопоставление.
            return _bestMap;
        }

        private void Prepare(BasicInput input)
        {
            // Начинаем текущее сопоставление с уже известных якорных пар.
            _currentMap = new Dictionary<int, int>(input.fixedMatches);

            // Лучшее сопоставление пока пустое.
            _bestMap = new Dictionary<int, int>();

            // Все target-вершины, занятые якорями, сразу считаются использованными.
            _usedTargets = new HashSet<int>(input.fixedMatches.Values);

            // Берём только те вершины source, которые ещё не закреплены якорями.
            _freeSource = input.sourceVertices
                .Where(v => !input.fixedMatches.ContainsKey(v.Id))
                .ToList();

            // Берём только те вершины target, которые ещё не заняты якорями.
            _freeTarget = input.targetVertices
                .Where(v => !_usedTargets.Contains(v.Id))
                .ToList();

            // Пока лучшая стоимость бесконечно большая.
            _bestCost = double.MaxValue;

            // Берём ту же самую cost-стратегию, что и для венгерского алгоритма.
            _costStrategy = new CostFactory().Build(input);

            // Если свободных вершин нет, то якорное решение уже является полным.
            if (_freeSource.Count == 0)
            {
                _bestMap = new Dictionary<int, int>(_currentMap);
                _bestCost = 0;
            }
        }

        private void TryMatch(int level, double currentCost)
        {
            // Если текущая стоимость уже хуже лучшей, дальше ветку можно не смотреть.
            if (currentCost >= _bestCost)
                return;

            // Если дошли до конца списка свободных source-вершин, сохраняем решение.
            if (level == _freeSource.Count)
            {
                SaveBest(currentCost);
                return;
            }

            // Берём текущую source-вершину, для которой ищем пару.
            var source = _freeSource[level];

            // Перебираем всех кандидатов из target.
            foreach (var target in _freeTarget)
            {
                // Если target уже используется, его брать нельзя.
                if (_usedTargets.Contains(target.Id))
                    continue;

                // Считаем стоимость текущей пары по общей стратегии.
                double pairCost = _costStrategy.Calc(source, target);

                // Прибавляем стоимость пары к уже накопленной стоимости.
                double nextCost = currentCost + pairCost;

                // Если новая стоимость уже хуже лучшей, нет смысла углубляться.
                if (nextCost >= _bestCost)
                    continue;

                // Временно назначаем текущую пару.
                Assign(source.Id, target.Id);

                // Идём на следующий уровень рекурсии.
                TryMatch(level + 1, nextCost);

                // Откатываем назначение назад после возврата из рекурсии.
                Unassign(source.Id, target.Id);
            }
        }

        private void Assign(int sourceId, int targetId)
        {
            // Добавляем пару в текущее сопоставление.
            _currentMap[sourceId] = targetId;

            // Помечаем target как занятый.
            _usedTargets.Add(targetId);
        }

        private void Unassign(int sourceId, int targetId)
        {
            // Убираем пару из текущего сопоставления.
            _currentMap.Remove(sourceId);

            // Освобождаем target для других веток перебора.
            _usedTargets.Remove(targetId);
        }

        private void SaveBest(double cost)
        {
            // Запоминаем новую лучшую стоимость.
            _bestCost = cost;

            // Копируем текущее сопоставление как лучшее найденное.
            _bestMap = new Dictionary<int, int>(_currentMap);
        }
    }
}
