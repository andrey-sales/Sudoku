using System;
using Microsoft.Xna.Framework;

namespace Sudoku
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using (Game game = new PlatformSudokuGame())
                game.Run();
        }
    }
}
