using System;

namespace Sudoku.Gameplay
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard,
        Expert,
    }

    public static class DifficultyExtensions
    {
        public static string Label(this Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return "Fácil";
                case Difficulty.Medium: return "Médio";
                case Difficulty.Hard: return "Difícil";
                case Difficulty.Expert: return "Especialista";
                default: throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        public static int TargetClues(this Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return 42;
                case Difficulty.Medium: return 34;
                case Difficulty.Hard: return 29;
                case Difficulty.Expert: return 25;
                default: throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }
    }
}
