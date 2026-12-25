using System;
using System.Collections.Generic;
using System.Text;

namespace app
{
    public static class TransportModule
    {
        public static long CalculateCost(
            int[,] tariffs,
            int[,] plan)
        {
            if (tariffs.GetLength(0) != plan.GetLength(0) ||
                tariffs.GetLength(1) != plan.GetLength(1))
            {
                throw new ArgumentException(
                    "Размеры матриц не совпадают");
            }

            long cost = 0;

            for (int i = 0; i < tariffs.GetLength(0); i++)
            {
                for (int j = 0; j < tariffs.GetLength(1); j++)
                {
                    cost += (long)tariffs[i, j] * plan[i, j];
                }
            }

            return cost;
        }
    }
}
