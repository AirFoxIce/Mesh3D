using Mesh3D.Core.Meshes;
using Mesh3D.Logic.Matching.Common;
using Mesh3D.Logic.Matching.Cost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Assignment
{
    public class AssignmentCost
    {
        private readonly CostFactory _costFactory = new CostFactory();

        public double[,] Build(
            List<Vertex> sourceList,
            List<Vertex> targetList,
            BasicInput input)
        {
            // Создаём квадратную матрицу стоимости.
            var cost = CreateMatrix(sourceList.Count);

            // Получаем единую стратегию расчёта стоимости.
            var strategy = _costFactory.Build(input);

            // Проходим по всем вершинам source.
            for (int row = 0; row < sourceList.Count; row++)
            {
                // Для каждой вершины source проходим по всем вершинам target.
                for (int col = 0; col < targetList.Count; col++)
                {
                    // Считаем стоимость сопоставления конкретной пары.
                    cost[row, col] = strategy.Calc(sourceList[row], targetList[col]);
                }
            }

            // Возвращаем заполненную матрицу.
            return cost;
        }

        private double[,] CreateMatrix(int size)
        {
            // Матрица квадратная, потому что ищется биекция 1 к 1.
            return new double[size, size];
        }
    }
}
