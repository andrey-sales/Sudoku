using System;
using System.Numerics;

namespace Sudoku.Gameplay
{
    public sealed class SudokuSolver
    {
        const int AllDigits = 0x3FE;

        readonly int[] _cells = new int[Board.SpaceCount];
        readonly int[] _rows = new int[Board.Size];
        readonly int[] _columns = new int[Board.Size];
        readonly int[] _boxes = new int[Board.Size];
        readonly int[] _firstSolution = new int[Board.SpaceCount];
        readonly Random _random;

        int _found;
        int _limit;

        public SudokuSolver(Random random = null)
        {
            _random = random;
        }

        public int CountSolutions(int[] clues, int limit)
        {
            _found = 0;
            _limit = limit;
            if (Load(clues))
                Search();
            return _found;
        }

        public bool HasUniqueSolution(int[] clues) => CountSolutions(clues, 2) == 1;

        public int[] Solve(int[] clues) =>
            CountSolutions(clues, 1) == 0 ? null : (int[])_firstSolution.Clone();

        bool Load(int[] clues)
        {
            if (clues.Length != Board.SpaceCount)
                throw new ArgumentException("O tabuleiro precisa ter 81 casas.", nameof(clues));

            Array.Clear(_rows, 0, _rows.Length);
            Array.Clear(_columns, 0, _columns.Length);
            Array.Clear(_boxes, 0, _boxes.Length);
            Array.Clear(_cells, 0, _cells.Length);

            for (int i = 0; i < clues.Length; i++)
            {
                if (clues[i] == 0)
                    continue;
                int bit = 1 << clues[i];
                if ((Candidates(i) & bit) == 0)
                    return false;
                Toggle(i, bit);
                _cells[i] = clues[i];
            }
            return true;
        }

        int Candidates(int index)
        {
            int row = index / Board.Size;
            int column = index % Board.Size;
            return AllDigits & ~(_rows[row] | _columns[column] | _boxes[row / 3 * 3 + column / 3]);
        }

        void Toggle(int index, int bit)
        {
            int row = index / Board.Size;
            int column = index % Board.Size;
            _rows[row] ^= bit;
            _columns[column] ^= bit;
            _boxes[row / 3 * 3 + column / 3] ^= bit;
        }

        void Search()
        {
            int best = -1;
            int bestCandidates = 0;
            int bestCount = 10;

            for (int i = 0; i < _cells.Length && bestCount > 1; i++)
            {
                if (_cells[i] != 0)
                    continue;
                int candidates = Candidates(i);
                int count = BitOperations.PopCount((uint)candidates);
                if (count < bestCount)
                {
                    best = i;
                    bestCandidates = candidates;
                    bestCount = count;
                }
            }

            if (best < 0)
            {
                if (_found == 0)
                    Array.Copy(_cells, _firstSolution, _cells.Length);
                _found++;
                return;
            }

            int offset = _random?.Next(Board.Size) ?? 0;
            for (int i = 0; i < Board.Size && _found < _limit; i++)
            {
                int digit = (i + offset) % Board.Size + 1;
                int bit = 1 << digit;
                if ((bestCandidates & bit) == 0)
                    continue;

                _cells[best] = digit;
                Toggle(best, bit);
                Search();
                Toggle(best, bit);
                _cells[best] = 0;
            }
        }
    }
}
