using Sudoku.UI;

namespace Sudoku
{
    public class PlatformSudokuGame : SudokuGame
    {
        public PlatformSudokuGame()
        {
            graphics.PreferredBackBufferWidth = GameLayout.Landscape.Width;
            graphics.PreferredBackBufferHeight = GameLayout.Landscape.Height;
            Window.AllowUserResizing = true;
            Window.Title = "Sudoku";
        }
    }
}
