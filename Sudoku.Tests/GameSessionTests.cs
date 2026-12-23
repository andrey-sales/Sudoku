using Sudoku.Gameplay;

namespace Sudoku.Tests;

public class GameSessionTests
{
    [Fact]
    public void PreencheACasaSelecionada()
    {
        GameSession session = TestPuzzles.Session();
        session.Select(0, 2);

        session.Enter(4);

        Assert.Equal(4, session.Board[0, 2].Value);
        Assert.Equal(0, session.Mistakes);
    }

    [Fact]
    public void NumeroErradoContaErroEFicaMarcado()
    {
        GameSession session = TestPuzzles.Session();
        session.Select(0, 2);

        session.Enter(9);

        Assert.True(session.Board[0, 2].IsWrong);
        Assert.Equal(1, session.Mistakes);
    }

    [Fact]
    public void PistaNaoPodeSerAlteradaNemApagada()
    {
        GameSession session = TestPuzzles.Session();
        session.Select(0, 0);

        session.Enter(1);
        session.Erase();

        Assert.Equal(5, session.Board[0, 0].Value);
        Assert.False(session.CanUndo);
    }

    [Fact]
    public void RepetirONumeroApagaACasa()
    {
        GameSession session = TestPuzzles.Session();
        session.Select(0, 2);

        session.Enter(4);
        session.Enter(4);

        Assert.True(session.Board[0, 2].IsEmpty);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void RecusaNumeroInvalido(int digit)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestPuzzles.Session().Enter(digit));
    }

    [Fact]
    public void NotasLigamEDesligamSemPreencher()
    {
        GameSession session = TestPuzzles.Session();
        session.Select(0, 2);
        session.ToggleNotesMode();

        session.Enter(1);
        session.Enter(4);
        session.Enter(1);

        Space space = session.Board[0, 2];
        Assert.True(space.IsEmpty);
        Assert.False(space.HasNote(1));
        Assert.True(space.HasNote(4));
        Assert.Equal(0, session.Mistakes);
    }

    [Fact]
    public void PreencherRemoveANotaDasVizinhas()
    {
        GameSession session = TestPuzzles.Session();
        session.ToggleNotesMode();
        session.Select(0, 3);
        session.Enter(4);
        session.Select(8, 3);
        session.Enter(4);
        session.ToggleNotesMode();

        session.Select(0, 2);
        session.Enter(4);

        Assert.False(session.Board[0, 3].HasNote(4));
        Assert.True(session.Board[8, 3].HasNote(4));
    }

    [Fact]
    public void DesfazerRestauraValoresENotas()
    {
        GameSession session = TestPuzzles.Session();
        session.ToggleNotesMode();
        session.Select(0, 3);
        session.Enter(4);
        session.ToggleNotesMode();
        session.Select(0, 2);
        session.Enter(4);
        session.Select(8, 0);

        session.Undo();

        Assert.True(session.Board[0, 2].IsEmpty);
        Assert.True(session.Board[0, 3].HasNote(4));
        Assert.Same(session.Board[0, 2], session.Selected);
    }

    [Fact]
    public void DesfazerSemHistoricoNaoFazNada()
    {
        GameSession session = TestPuzzles.Session();

        session.Undo();

        Assert.False(session.CanUndo);
    }

    [Fact]
    public void DicaRevelaETravaACasaSelecionada()
    {
        GameSession session = TestPuzzles.Session();
        session.Select(0, 2);
        session.Enter(9);

        Assert.True(session.UseHint());

        Space space = session.Board[0, 2];
        Assert.Equal(4, space.Value);
        Assert.True(space.IsLocked);
        Assert.Equal(1, session.Hints);
    }

    [Fact]
    public void DicaEmCasaPreenchidaEscolheOutra()
    {
        GameSession session = TestPuzzles.AlmostSolved(3, 40);
        session.Select(0, 0);

        Assert.True(session.UseHint());

        Assert.Contains(session.Selected.Index, new[] { 3, 40 });
        Assert.False(session.IsCompleted);
    }

    [Fact]
    public void PreencherAUltimaCasaTerminaOJogo()
    {
        GameSession session = TestPuzzles.AlmostSolved(0);
        session.Select(0, 0);
        session.Tick(10);

        session.Enter(5);
        session.Tick(10);
        session.Enter(1);

        Assert.True(session.IsCompleted);
        Assert.Equal(10, session.ElapsedSeconds);
        Assert.Equal(5, session.Board[0, 0].Value);
        Assert.False(session.CanUndo);
    }

    [Fact]
    public void TabuleiroCheioComErroNaoTermina()
    {
        GameSession session = TestPuzzles.AlmostSolved(0);
        session.Select(0, 0);

        session.Enter(1);

        Assert.False(session.IsCompleted);
    }

    [Theory]
    [InlineData(0, 0, -1, 0, 8, 0)]
    [InlineData(0, 0, 0, -1, 0, 8)]
    [InlineData(8, 8, 1, 0, 0, 8)]
    [InlineData(4, 4, 0, 1, 4, 5)]
    public void SelecaoDaAVoltaNasBordas(int row, int column, int rows, int columns, int newRow, int newColumn)
    {
        GameSession session = TestPuzzles.Session();
        session.Select(row, column);

        session.MoveSelection(rows, columns);

        Assert.Same(session.Board[newRow, newColumn], session.Selected);
    }
}
