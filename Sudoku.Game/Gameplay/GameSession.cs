using System;
using System.Collections.Generic;

namespace Sudoku.Gameplay
{
    public sealed class GameSession
    {
        readonly Stack<Snapshot> _history = new Stack<Snapshot>();
        readonly Random _random;

        public GameSession(Puzzle puzzle, Difficulty difficulty, Random random = null)
        {
            Board = new Board(puzzle);
            Difficulty = difficulty;
            Selected = Board[4, 4];
            _random = random ?? new Random();
        }

        public Board Board { get; }

        public Difficulty Difficulty { get; }

        public Space Selected { get; private set; }

        public bool NotesMode { get; private set; }

        public int Mistakes { get; private set; }

        public int Hints { get; private set; }

        public double ElapsedSeconds { get; private set; }

        public bool CanUndo => _history.Count > 0 && !IsCompleted;

        public bool IsCompleted { get; private set; }

        public void Tick(double seconds)
        {
            if (!IsCompleted)
                ElapsedSeconds += seconds;
        }

        public void Select(int row, int column) => Selected = Board[row, column];

        public void MoveSelection(int rows, int columns) =>
            Select(Wrap(Selected.Row + rows), Wrap(Selected.Column + columns));

        public void ToggleNotesMode() => NotesMode = !NotesMode;

        public void Enter(int digit)
        {
            if (digit < 1 || digit > Board.Size)
                throw new ArgumentOutOfRangeException(nameof(digit));
            if (IsCompleted || Selected.IsLocked)
                return;

            if (NotesMode)
                ToggleNote(digit);
            else
                Place(digit);
        }

        public void Erase()
        {
            if (IsCompleted || Selected.IsLocked || (Selected.IsEmpty && Selected.Notes == 0))
                return;

            SaveSnapshot();
            Selected.Value = 0;
            Selected.Notes = 0;
        }

        public bool UseHint()
        {
            if (IsCompleted)
                return false;

            Space target = NeedsHint(Selected) ? Selected : PickHintTarget();
            if (target == null)
                return false;

            SaveSnapshot();
            Selected = target;
            target.Value = target.Solution;
            target.Notes = 0;
            target.IsHint = true;
            Hints++;
            ClearPeerNotes(target);
            IsCompleted = Board.IsSolved;
            return true;
        }

        public void Undo()
        {
            if (CanUndo)
                Selected = _history.Pop().Restore(Board);
        }

        void ToggleNote(int digit)
        {
            if (!Selected.IsEmpty)
                return;

            SaveSnapshot();
            Selected.Notes ^= 1 << digit;
        }

        void Place(int digit)
        {
            if (Selected.Value == digit)
            {
                Erase();
                return;
            }

            SaveSnapshot();
            Selected.Value = digit;
            Selected.Notes = 0;

            if (Selected.IsWrong)
            {
                Mistakes++;
                return;
            }

            ClearPeerNotes(Selected);
            IsCompleted = Board.IsSolved;
        }

        void ClearPeerNotes(Space source)
        {
            foreach (Space space in Board.Spaces)
                if (space.IsPeerOf(source))
                    space.Notes &= ~(1 << source.Value);
        }

        Space PickHintTarget()
        {
            var candidates = new List<Space>();
            foreach (Space space in Board.Spaces)
                if (NeedsHint(space))
                    candidates.Add(space);
            return candidates.Count == 0 ? null : candidates[_random.Next(candidates.Count)];
        }

        static bool NeedsHint(Space space) => space.Value != space.Solution;

        static int Wrap(int value) => (value + Board.Size) % Board.Size;

        void SaveSnapshot() => _history.Push(new Snapshot(Board, Selected));

        sealed class Snapshot
        {
            readonly (int Value, int Notes, bool IsHint)[] _spaces = new (int, int, bool)[Board.SpaceCount];
            readonly Space _selected;

            public Snapshot(Board board, Space selected)
            {
                _selected = selected;
                for (int i = 0; i < _spaces.Length; i++)
                {
                    Space space = board.Spaces[i];
                    _spaces[i] = (space.Value, space.Notes, space.IsHint);
                }
            }

            public Space Restore(Board board)
            {
                for (int i = 0; i < _spaces.Length; i++)
                {
                    Space space = board.Spaces[i];
                    (space.Value, space.Notes, space.IsHint) = _spaces[i];
                }
                return _selected;
            }
        }
    }
}
