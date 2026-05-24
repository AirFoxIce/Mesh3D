using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Matching.Assignment
{
    public class AssignmentSolver
    {
        public int[] Solve(double[,] cost)
        {
            int size = cost.GetLength(0);

            if (size != cost.GetLength(1))
                throw new ArgumentException("Матрица стоимости должна быть квадратной.");

            if (size == 0)
                return new int[0];

            int[] colMatch = new int[size + 1];
            double[] rowPot = new double[size + 1];
            double[] colPot = new double[size + 1];
            int[] way = new int[size + 1];

            for (int col = 0; col <= size; col++)
                colMatch[col] = -1;

            for (int row = 1; row <= size; row++)
            {
                colMatch[0] = row;

                double[] min = new double[size + 1];
                bool[] used = new bool[size + 1];

                for (int col = 0; col <= size; col++)
                    min[col] = double.MaxValue;

                int freeCol = 0;

                do
                {
                    used[freeCol] = true;

                    int currentRow = colMatch[freeCol];
                    int nextCol = 0;
                    double delta = double.MaxValue;

                    for (int col = 1; col <= size; col++)
                    {
                        if (used[col])
                            continue;

                        double value =
                            cost[currentRow - 1, col - 1]
                            - rowPot[currentRow]
                            - colPot[col];

                        if (value < min[col])
                        {
                            min[col] = value;
                            way[col] = freeCol;
                        }

                        if (min[col] < delta)
                        {
                            delta = min[col];
                            nextCol = col;
                        }
                    }

                    for (int col = 0; col <= size; col++)
                    {
                        if (used[col])
                        {
                            rowPot[colMatch[col]] += delta;
                            colPot[col] -= delta;
                        }
                        else
                        {
                            min[col] -= delta;
                        }
                    }

                    freeCol = nextCol;
                }
                while (colMatch[freeCol] != -1);

                do
                {
                    int prevCol = way[freeCol];

                    colMatch[freeCol] = colMatch[prevCol];
                    freeCol = prevCol;
                }
                while (freeCol != 0);
            }

            int[] result = new int[size];

            for (int col = 1; col <= size; col++)
            {
                int row = colMatch[col] - 1;

                result[row] = col - 1;
            }

            return result;
        }
    }
}
