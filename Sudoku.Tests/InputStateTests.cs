using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Sudoku.Input;

namespace Sudoku.Tests;

public class InputStateTests
{
    readonly InputState _input = new InputState();

    [Fact]
    public void TeclaSeguradaContaUmaVez()
    {
        Frame(keys: Keys.N);
        Assert.True(_input.WasPressed(Keys.N));

        Frame(keys: Keys.N);
        Assert.False(_input.WasPressed(Keys.N));
    }

    [Fact]
    public void ToqueRapidoEntreQuadrosNaoSePerde()
    {
        _input.QueueKeyPress(Keys.D7);

        Frame();
        Assert.Equal(7, _input.PressedDigit());

        Frame();
        Assert.Equal(0, _input.PressedDigit());
    }

    [Theory]
    [InlineData(Keys.D1, 1)]
    [InlineData(Keys.D9, 9)]
    [InlineData(Keys.NumPad1, 1)]
    [InlineData(Keys.NumPad9, 9)]
    [InlineData(Keys.D0, 0)]
    public void LeNumerosDasDuasFileirasDoTeclado(Keys key, int digit)
    {
        Frame(keys: key);

        Assert.Equal(digit, _input.PressedDigit());
    }

    [Fact]
    public void CliqueSeguradoContaUmaVez()
    {
        Frame(new Vector2(10, 20), true);
        Assert.True(_input.PointerPressed);
        Assert.Equal(new Vector2(10, 20), _input.Pointer);

        Frame(new Vector2(10, 20), true);
        Assert.False(_input.PointerPressed);
    }

    [Fact]
    public void PonteiroExternoIgnoraOMouseENaoDuplicaOToque()
    {
        _input.UsesExternalPointer = true;
        _input.QueuePointerPress(new Vector2(30, 40));

        Frame(new Vector2(1, 1), true);
        Assert.True(_input.PointerPressed);
        Assert.Equal(new Vector2(30, 40), _input.Pointer);

        Frame(new Vector2(1, 1), false);
        Frame(new Vector2(1, 1), true);
        Assert.False(_input.PointerPressed);
    }

    [Fact]
    public void DoisToquesRapidosSaoEntreguesEmOrdem()
    {
        _input.UsesExternalPointer = true;
        _input.QueuePointerPress(new Vector2(1, 1));
        _input.QueuePointerPress(new Vector2(2, 2));

        Frame();
        Assert.Equal(new Vector2(1, 1), _input.Pointer);
        Frame();
        Assert.True(_input.PointerPressed);
        Assert.Equal(new Vector2(2, 2), _input.Pointer);
    }

    void Frame(Vector2 mouse = default, bool mouseDown = false, params Keys[] keys) =>
        _input.Update(new KeyboardState(keys),
            new MouseState((int)mouse.X, (int)mouse.Y, 0,
                mouseDown ? ButtonState.Pressed : ButtonState.Released,
                ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released),
            position => position);
}
