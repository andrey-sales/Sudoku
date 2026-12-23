namespace Sudoku.Gameplay
{
    public sealed class Puzzle
    {
        public Puzzle(int[] clues, int[] solution)
        {
            Clues = clues;
            Solution = solution;
        }

        public int[] Clues { get; }

        public int[] Solution { get; }

        public int ClueCount
        {
            get
            {
                int count = 0;
                foreach (int clue in Clues)
                    if (clue != 0)
                        count++;
                return count;
            }
        }
    }
}
