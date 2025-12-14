using System;
using System.Linq;

namespace lab6
{
    public enum KnapsackCrossoverType
    {
        OnePoint = 1,
        Alternating = 2,
        Uniform = 3
    }

    public enum KnapsackMutationType
    {
        BitFlipOne = 1,
        BitSwap = 2
    }

    public static class KnapsackOperators
    {
        private static readonly Random _rng = new Random();

        public static int[] OnePointCrossover(int[] p1, int[] p2)
        {
            int n = p1.Length;
            int cut = _rng.Next(1, n);

            int[] child = new int[n];
            for (int i = 0; i < cut; i++)
                child[i] = p1[i];
            for (int i = cut; i < n; i++)
                child[i] = p2[i];

            return child;
        }

        // Чергування бітів з випадковим вибором з якого батька почати
        public static int[] AlternatingCrossover(int[] p1, int[] p2)
        {
            int n = p1.Length;
            int[] child = new int[n];

            bool takeFromFirst = _rng.NextDouble() < 0.5;

            for (int i = 0; i < n; i++)
            {
                child[i] = takeFromFirst ? p1[i] : p2[i];
                takeFromFirst = !takeFromFirst;
            }

            return child;
        }

        public static int[] UniformCrossover(int[] p1, int[] p2)
        {
            int n = p1.Length;
            int[] child = new int[n];

            for (int i = 0; i < n; i++)
            {
                if (_rng.NextDouble() < 0.5)
                    child[i] = p1[i];
                else
                    child[i] = p2[i];
            }
            return child;
        }

        // Мутація один біт
        public static void MutateBitFlipOne(int[] ind)
        {
            int idx = _rng.Next(ind.Length);
            ind[idx] = ind[idx] == 0 ? 1 : 0;
        }

        // Мутація обмін двох випадкових бітів
        public static void MutateBitSwap(int[] ind)
        {
            int n = ind.Length;
            if (n < 2) return;

            int i = _rng.Next(n);
            int j = _rng.Next(n);

            if (i == j)
            {
                j = (j + 1) % n;
            }

            int tmp = ind[i];
            ind[i] = ind[j];
            ind[j] = tmp;
        }

        // 1. Greedy Repair & Optimize
        // Лагодження перенавантажених хромосом і жадібне доповнення за Value/Weight
        public static void GreedyRepairAndOptimize(
            int[] chrom,
            int[] weights,
            int[] values,
            int capacity)
        {
            int n = chrom.Length;
            int totalWeight = 0;

            for (int i = 0; i < n; i++)
            {
                if (chrom[i] == 1)
                    totalWeight += weights[i];
            }

            // Repair: якщо вага більша за місткість, видаляємо предмети
            if (totalWeight > capacity)
            {
                var selected = Enumerable.Range(0, n)
                    .Where(i => chrom[i] == 1)
                    .OrderBy(i => (double)values[i] / weights[i])
                    .ToList();

                foreach (int i in selected)
                {
                    chrom[i] = 0;
                    totalWeight -= weights[i];
                    if (totalWeight <= capacity)
                        break;
                }
            }

            // Optimize: додаємо найвигідніші предмети, які ще не взяті
            var notSelected = Enumerable.Range(0, n)
                .Where(i => chrom[i] == 0)
                .OrderByDescending(i => (double)values[i] / weights[i]);

            foreach (int i in notSelected)
            {
                if (totalWeight + weights[i] <= capacity)
                {
                    chrom[i] = 1;
                    totalWeight += weights[i];
                }
            }
        }

        // 2. Swap Heuristic (2 Opt для рюкзака)
        // Пробуємо замінити один предмет у рюкзаку на інший з кращою цінністю
        public static void SwapHeuristic(
            int[] chrom,
            int[] weights,
            int[] values,
            int capacity)
        {
            int n = chrom.Length;

            int totalWeight = 0;
            int totalValue = 0;
            for (int i = 0; i < n; i++)
            {
                if (chrom[i] == 1)
                {
                    totalWeight += weights[i];
                    totalValue += values[i];
                }
            }

            bool improved = true;

            while (improved)
            {
                improved = false;

                int bestDeltaValue = 0;
                int bestI = -1;
                int bestJ = -1;

                // шукаємо найкращу заміну (i взятий, j не взятий)
                for (int i = 0; i < n; i++)
                {
                    if (chrom[i] != 1) continue;

                    for (int j = 0; j < n; j++)
                    {
                        if (chrom[j] != 0) continue;
                        if (i == j) continue;

                        int newWeight = totalWeight - weights[i] + weights[j];
                        if (newWeight > capacity) continue;

                        int deltaValue = values[j] - values[i];
                        if (deltaValue > bestDeltaValue)
                        {
                            bestDeltaValue = deltaValue;
                            bestI = i;
                            bestJ = j;
                        }
                    }
                }

                if (bestDeltaValue > 0 && bestI != -1 && bestJ != -1)
                {
                    // виконуємо обмін
                    chrom[bestI] = 0;
                    chrom[bestJ] = 1;

                    totalWeight = totalWeight - weights[bestI] + weights[bestJ];
                    totalValue = totalValue - values[bestI] + values[bestJ];

                    improved = true;
                }
            }
        }
    }
}
