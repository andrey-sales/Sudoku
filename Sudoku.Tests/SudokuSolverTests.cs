using Sudoku.Gameplay;

namespace Sudoku.Tests;

public class SudokuSolverTests
{
    [Fact]
    public void ResolveTabuleiroConhecido()
    {
        int[] solution = new SudokuSolver().Solve(TestPuzzles.Parse(TestPuzzles.Clues));

        Assert.Equal(TestPuzzles.Parse(TestPuzzles.Solution), solution);
    }

    [Fact]
    public void ReconheceSolucaoUnica()
    {
        Assert.True(new SudokuSolver().HasUniqueSolution(TestPuzzles.Parse(TestPuzzles.Clues)));
    }

    [Fact]
    public void ContagemParaNoLimite()
    {
        Assert.Equal(5, new SudokuSolver().CountSolutions(new int[Board.SpaceCount], 5));
    }

    [Theory]
    [InlineData(0, 8)]
    [InlineData(0, 72)]
    [InlineData(0, 20)]
    public void RecusaNumeroRepetidoNaLinhaColunaOuBloco(int first, int second)
    {
        var clues = new int[Board.SpaceCount];
        clues[first] = 7;
        clues[second] = 7;

        Assert.Equal(0, new SudokuSolver().CountSolutions(clues, 2));
        Assert.Null(new SudokuSolver().Solve(clues));
    }

    [Fact]
    public void NaoAlteraAsPistasRecebidas()
    {
        int[] clues = TestPuzzles.Parse(TestPuzzles.Clues);

        new SudokuSolver().Solve(clues);

        Assert.Equal(TestPuzzles.Parse(TestPuzzles.Clues), clues);
    }

    [Fact]
    public void RecusaTabuleiroComTamanhoErrado()
    {
        Assert.Throws<ArgumentException>(() => new SudokuSolver().Solve(new int[80]));
    }
}
