using System;

namespace Sudoku.Gameplay
{
    public sealed class PuzzleGenerator
    {
        readonly Random _random;

        public PuzzleGenerator(Random random = null)
        {
            _random = random ?? new Random();
        }

        public Puzzle Generate(Difficulty difficulty)
        {
            int[] solution = CreateSolution();
            var clues = (int[])solution.Clone();
            var solver = new SudokuSolver();
            int remaining = Board.SpaceCount;
            int target = difficulty.TargetClues();

            foreach (int index in Shuffled(Board.SpaceCount))
            {
                if (remaining == target)
                    break;

                int removed = clues[index];
                clues[index] = 0;
                if (solver.HasUniqueSolution(clues))
                    remaining--;
                else
                    clues[index] = removed;
            }

            return new Puzzle(clues, solution);
        }

        int[] CreateSolution()
        {
            var seed = new int[Board.SpaceCount];
            int[] firstRow = Shuffled(Board.Size);
            for (int i = 0; i < Board.Size; i++)
                seed[i] = firstRow[i] + 1;
            return new SudokuSolver(_random).Solve(seed);
        }

        int[] Shuffled(int count)
        {
            var items = new int[count];
            for (int i = 0; i < count; i++)
                items[i] = i;
            for (int i = count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
            return items;
        }
    }
}
