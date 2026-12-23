namespace Sudoku.Gameplay
{
    public sealed class Space
    {
        public Space(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public int Row { get; }

        public int Column { get; }

        public int Box => Row / 3 * 3 + Column / 3;

        public int Index => Row * Board.Size + Column;

        public int Value { get; internal set; }

        public int Solution { get; internal set; }

        public bool IsGiven { get; internal set; }

        public bool IsHint { get; internal set; }

        public int Notes { get; internal set; }

        public bool IsEmpty => Value == 0;

        public bool IsLocked => IsGiven || IsHint;

        public bool IsWrong => Value != 0 && Value != Solution;

        public bool HasNote(int digit) => (Notes & (1 << digit)) != 0;

        public bool IsPeerOf(Space other) =>
            other != this && (other.Row == Row || other.Column == Column || other.Box == Box);
    }
}
