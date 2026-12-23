using Sudoku.Gameplay;

namespace Sudoku.Tests;

public class BoardTests
{
    [Fact]
    public void PistasFicamTravadas()
    {
        var board = new Board(TestPuzzles.Classic());

        Assert.True(board[0, 0].IsLocked);
        Assert.Equal(5, board[0, 0].Value);
        Assert.False(board[0, 2].IsLocked);
        Assert.True(board[0, 2].IsEmpty);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(4, 4, 4)]
    [InlineData(2, 8, 2)]
    [InlineData(8, 0, 6)]
    [InlineData(8, 8, 8)]
    public void CalculaOBlocoDaCasa(int row, int column, int box)
    {
        Assert.Equal(box, new Board(TestPuzzles.Classic())[row, column].Box);
    }

    [Fact]
    public void CadaCasaTemVinteVizinhas()
    {
        var board = new Board(TestPuzzles.Classic());

        Assert.All(board.Spaces, space => Assert.Equal(20, board.Spaces.Count(space.IsPeerOf)));
    }

    [Fact]
    public void ContaQuantosNumerosFaltam()
    {
        var board = new Board(TestPuzzles.Classic());

        Assert.Equal(9 - TestPuzzles.Clues.Count(c => c == '8'), board.Remaining(8));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(9, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 9)]
    public void RecusaCasaForaDoTabuleiro(int row, int column)
    {
        var board = new Board(TestPuzzles.Classic());

        Assert.Throws<ArgumentOutOfRangeException>(() => board[row, column]);
    }
}
