using Microsoft.Xna.Framework;
using Sudoku.UI;

namespace Sudoku.Tests;

public class GameLayoutTests
{
    [Fact]
    public void EscolheOLayoutPelaProporcaoDaTela()
    {
        Assert.Same(GameLayout.Landscape, GameLayout.For(1920, 1080));
        Assert.Same(GameLayout.Portrait, GameLayout.For(390, 844));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ControlesCabemNaTelaSemSobrepor(bool portrait)
    {
        GameLayout layout = Pick(portrait);
        var areas = new List<Rectangle> { layout.BoardArea, layout.Header, layout.PauseButton, layout.MenuButton };
        areas.AddRange(Enumerable.Range(1, 9).Select(layout.DigitButton));
        areas.AddRange(Enumerable.Range(0, 4).Select(layout.ActionButton));
        var screen = new Rectangle(0, 0, layout.Width, layout.Height);

        for (int i = 0; i < areas.Count; i++)
        {
            Assert.True(screen.Contains(areas[i]));
            for (int j = i + 1; j < areas.Count; j++)
                Assert.False(areas[i].Intersects(areas[j]));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CentroDeCadaCasaLevaAEla(bool portrait)
    {
        GameLayout layout = Pick(portrait);

        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                Point center = layout.SpaceArea(row, column).Center;
                Assert.True(layout.TryGetSpace(new Vector2(center.X, center.Y), out int foundRow, out int foundColumn));
                Assert.Equal((row, column), (foundRow, foundColumn));
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ToqueForaDoTabuleiroNaoSelecionaCasa(bool portrait)
    {
        GameLayout layout = Pick(portrait);
        Rectangle area = layout.BoardArea;

        Assert.False(layout.TryGetSpace(new Vector2(area.Left - 1, area.Top + 5), out _, out _));
        Assert.False(layout.TryGetSpace(new Vector2(area.Right + 1, area.Top + 5), out _, out _));
        Assert.False(layout.TryGetSpace(new Vector2(area.Left + 5, area.Top - 1), out _, out _));
        Assert.False(layout.TryGetSpace(new Vector2(area.Left + 5, area.Bottom + 1), out _, out _));
    }

    static GameLayout Pick(bool portrait) => portrait ? GameLayout.Portrait : GameLayout.Landscape;
}
