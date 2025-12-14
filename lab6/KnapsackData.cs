using System;

namespace lab6
{
    public class KnapsackData
    {
        public int ItemCount { get; }
        public int Capacity { get; }

        public int[] Weights { get; }
        public int[] Values { get; }

        private readonly Random _rng = new Random(34);

        public KnapsackData(int itemCount, int capacity,
                            int minWeight, int maxWeight,
                            int minValue, int maxValue)
        {
            ItemCount = itemCount;
            Capacity = capacity;

            Weights = new int[itemCount];
            Values = new int[itemCount];

            for (int i = 0; i < itemCount; i++)
            {
                Weights[i] = _rng.Next(minWeight, maxWeight + 1);
                Values[i] = _rng.Next(minValue, maxValue + 1);
            }
        }

        // Фітнес функція
        public int Evaluate(int[] chromosome)
        {
            int totalWeight = 0;
            int totalValue = 0;

            for (int i = 0; i < ItemCount; i++)
            {
                if (chromosome[i] == 1)
                {
                    totalWeight += Weights[i];
                    totalValue += Values[i];
                }
            }

            if (totalWeight <= Capacity)
            {
                return totalValue;
            }
            else
            {
                int overweight = totalWeight - Capacity;
                int penalty = overweight * 10;
                return totalValue - penalty;
            }
        }

        public void PrintBestSolution(int[] chromosome)
        {
            int totalWeight = 0;
            int totalValue = 0;

            for (int i = 0; i < ItemCount; i++)
            {
                if (chromosome[i] == 1)
                {
                    totalWeight += Weights[i];
                    totalValue += Values[i];
                }
            }

            Console.WriteLine("=== КРАЩЕ ЗНАЙДЕНЕ РІШЕННЯ ===");
            Console.WriteLine($"Сумарна вага:      {totalWeight}");
            Console.WriteLine($"Сумарна цінність:  {totalValue}");

            Console.WriteLine("\nВибрані предмети (індекс  вага  цінність):");
            for (int i = 0; i < ItemCount; i++)
            {
                if (chromosome[i] == 1)
                {
                    Console.WriteLine($"{i,3}: w = {Weights[i],2}, v = {Values[i],2}");
                }
            }
        }
    }
}
