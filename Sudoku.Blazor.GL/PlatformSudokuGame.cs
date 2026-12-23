namespace Sudoku
{
    public class PlatformSudokuGame : SudokuGame
    {
        public PlatformSudokuGame()
        {
            CanExit = false;
            UsesExternalPointer = true;
        }
    }
}
