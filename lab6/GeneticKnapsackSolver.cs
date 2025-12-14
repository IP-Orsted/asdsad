using System;
using System.Collections.Generic;
using System.Linq;

namespace lab6
{
    public class ScoredIndividual
    {
        public int[] Chrom { get; set; }
        public int Fit { get; set; }

        public ScoredIndividual(int[] chrom, int fit)
        {
            Chrom = chrom;
            Fit = fit;
        }
    }

    public enum LocalImprovementType
    {
        None = 0,
        GreedyRepairOptimize = 1,
        SwapHeuristic = 2
    }

    public class GeneticKnapsackSolver
    {
        private readonly KnapsackData _data;
        private readonly Random _rng = new Random();

        private int _popSize = 100;
        private int _generations = 1000;
        private double _mutationRate = 0.1;
        private int _elitism = 2;

        public GeneticKnapsackSolver(KnapsackData data)
        {
            _data = data;
        }

        public void Run(KnapsackCrossoverType crossType,
                        KnapsackMutationType mutType,
                        LocalImprovementType localType)
        {
            Console.WriteLine($"\nСтарт для задачі рюкзака");
            Console.WriteLine($"Схрещування  {crossType}   мутація  {mutType}");
            Console.WriteLine($"Локальне покращення  {localType}\n");

            List<int[]> population = InitializePopulation();
            int bestGlobalFit = int.MinValue;
            int[] bestGlobalChrom = null;

            for (int gen = 0; gen < _generations; gen++)
            {
                var scored = population
                    .Select(ch => new ScoredIndividual(ch, _data.Evaluate(ch)))
                    .OrderByDescending(x => x.Fit)
                    .ToList();

                if (scored[0].Fit > bestGlobalFit)
                {
                    bestGlobalFit = scored[0].Fit;
                    bestGlobalChrom = (int[])scored[0].Chrom.Clone();
                }

                if (gen % 50 == 0)
                {
                    Console.WriteLine($"Покоління {gen,4}   найкращий фітнес = {bestGlobalFit}");
                }

                List<int[]> newPop = new List<int[]>();

                // Елітизм
                for (int i = 0; i < _elitism; i++)
                    newPop.Add((int[])scored[i].Chrom.Clone());

                // Решта популяції
                while (newPop.Count < _popSize)
                {
                    int[] p1 = TournamentSelect(scored);
                    int[] p2 = TournamentSelect(scored);

                    int[] child;
                    switch (crossType)
                    {
                        case KnapsackCrossoverType.Alternating:
                            child = KnapsackOperators.AlternatingCrossover(p1, p2);
                            break;
                        case KnapsackCrossoverType.Uniform:
                            child = KnapsackOperators.UniformCrossover(p1, p2);
                            break;
                        default:
                            child = KnapsackOperators.OnePointCrossover(p1, p2);
                            break;
                    }

                    if (_rng.NextDouble() < _mutationRate)
                    {
                        switch (mutType)
                        {
                            case KnapsackMutationType.BitFlipOne:
                                KnapsackOperators.MutateBitFlipOne(child);
                                break;

                            case KnapsackMutationType.BitSwap:
                                KnapsackOperators.MutateBitSwap(child);
                                break;
                        }
                    }

                    newPop.Add(child);
                }

                // Локальне покращення з 550 покоління, кожні 50 поколінь
                if (localType != LocalImprovementType.None &&
                    gen >= 550 &&
                    gen % 50 == 0)
                {
                    ApplyLocalImprovement(newPop, localType);
                    Console.WriteLine($"   Виконано локальне покращення: {localType}");
                }

                population = newPop;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n--- ФІНІШ після {_generations} поколінь ---");
            Console.WriteLine($"Найкращий фітнес: {bestGlobalFit}");
            Console.ResetColor();

            if (bestGlobalChrom != null)
            {
                _data.PrintBestSolution(bestGlobalChrom);
            }
        }

        private List<int[]> InitializePopulation()
        {
            var pop = new List<int[]>();
            for (int i = 0; i < _popSize; i++)
            {
                int[] chrom = new int[_data.ItemCount];
                for (int j = 0; j < _data.ItemCount; j++)
                {
                    chrom[j] = _rng.NextDouble() < 0.5 ? 1 : 0;
                }
                pop.Add(chrom);
            }
            return pop;
        }

        private int[] TournamentSelect(List<ScoredIndividual> scoredPop)
        {
            int k = 5;
            int bestIdx = -1;
            int bestFit = int.MinValue;

            for (int i = 0; i < k; i++)
            {
                int idx = _rng.Next(scoredPop.Count);
                int fit = scoredPop[idx].Fit;
                if (fit > bestFit)
                {
                    bestFit = fit;
                    bestIdx = idx;
                }
            }

            return (int[])scoredPop[bestIdx].Chrom;
        }

        private void ApplyLocalImprovement(List<int[]> population, LocalImprovementType type)
        {
            foreach (var ind in population)
            {
                switch (type)
                {
                    case LocalImprovementType.GreedyRepairOptimize:
                        KnapsackOperators.GreedyRepairAndOptimize(
                            ind,
                            _data.Weights,
                            _data.Values,
                            _data.Capacity
                        );
                        break;

                    case LocalImprovementType.SwapHeuristic:
                        KnapsackOperators.SwapHeuristic(
                            ind,
                            _data.Weights,
                            _data.Values,
                            _data.Capacity
                        );
                        break;
                }
            }
        }
    }
}
