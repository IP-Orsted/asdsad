using System;

namespace lab6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Генерація даних для задачі рюкзака...");

            // 100 предметів, місткість 500
            KnapsackData data = new KnapsackData(
                itemCount: 100,
                capacity: 500,
                minWeight: 1,
                maxWeight: 20,
                minValue: 2,
                maxValue: 30
            );

            GeneticKnapsackSolver solver = new GeneticKnapsackSolver(data);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ГЕНЕТИЧНИЙ АЛГОРИТМ ДЛЯ ЗАДАЧІ РЮКЗАКА ===");
                Console.WriteLine($"Кількість предметів: {data.ItemCount}, місткість рюкзака: {data.Capacity}");
                Console.WriteLine("-------------------------------------------------\n");

                Console.WriteLine("1. Оператор схрещування");
                Console.WriteLine("   1  Одноточковий");
                Console.WriteLine("   2  Чергування бітів (alternating)");
                Console.WriteLine("   3  Рівномірний (uniform)");
                KnapsackCrossoverType cOp =
                    (KnapsackCrossoverType)ReadInt("Ваш вибір (1 3): ", 1, 3);

                Console.WriteLine("\n2. Оператор мутації");
                Console.WriteLine("   1  Bit flip одного біта");
                Console.WriteLine("   2  Обмін двох випадкових бітів");
                KnapsackMutationType mOp =
                    (KnapsackMutationType)ReadInt("Ваш вибір (1 2): ", 1, 2);

                Console.WriteLine("\n3. Локальне покращення (з 550 покоління, кожні 50 поколінь)");
                Console.WriteLine("   0  Без локального покращення");
                Console.WriteLine("   1  Greedy Repair & Optimize (рекомендовано)");
                Console.WriteLine("   2  Swap Heuristic (2 Opt)");
                LocalImprovementType lOp =
                    (LocalImprovementType)ReadInt("Ваш вибір (0 2): ", 0, 2);

                solver.Run(cOp, mOp, lOp);

                Console.WriteLine("\nНатисніть Enter щоб спробувати інші параметри або 'q' для виходу");
                string input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input) && input.ToLower() == "q")
                    break;
            }
        }

        static int ReadInt(string msg, int min, int max)
        {
            int val;
            do
            {
                Console.Write(msg);
            } while (!int.TryParse(Console.ReadLine(), out val) || val < min || val > max);
            return val;
        }
    }
}
