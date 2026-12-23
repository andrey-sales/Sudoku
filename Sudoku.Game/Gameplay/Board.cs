using System;
using System.Collections.Generic;

namespace Sudoku.Gameplay
{
    public sealed class Board
    {
        public const int Size = 9;
        public const int SpaceCount = Size * Size;

        readonly Space[] _spaces = new Space[SpaceCount];

        public Board(Puzzle puzzle)
        {
            for (int i = 0; i < SpaceCount; i++)
            {
                _spaces[i] = new Space(i / Size, i % Size)
                {
                    Value = puzzle.Clues[i],
                    Solution = puzzle.Solution[i],
                    IsGiven = puzzle.Clues[i] != 0,
                };
            }
        }

        public IReadOnlyList<Space> Spaces => _spaces;

        public Space this[int row, int column]
        {
            get
            {
                if (row < 0 || row >= Size)
                    throw new ArgumentOutOfRangeException(nameof(row));
                if (column < 0 || column >= Size)
                    throw new ArgumentOutOfRangeException(nameof(column));
                return _spaces[row * Size + column];
            }
        }

        public bool IsSolved
        {
            get
            {
                foreach (Space space in _spaces)
                    if (space.Value != space.Solution)
                        return false;
                return true;
            }
        }

        public int Remaining(int digit)
        {
            int remaining = Size;
            foreach (Space space in _spaces)
                if (space.Value == digit && !space.IsWrong)
                    remaining--;
            return remaining;
        }
    }
}
