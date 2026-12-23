using Microsoft.JSInterop;
using Microsoft.Xna.Framework;

namespace Sudoku.Pages
{
    public partial class Index
    {
        Game _game;

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);

            if (firstRender)
            {
                JsRuntime.InvokeAsync<object>("initRenderJS", DotNetObjectReference.Create(this));
            }
        }

        [JSInvokable]
        public void TickDotNet(int width, int height)
        {
            if (_game == null)
            {
                _game = new PlatformSudokuGame();
                _game.Run();
            }

            if (_game is SudokuGame sized)
                sized.ResizeBackBuffer(width, height);

            _game.Tick();
        }

        [JSInvokable]
        public void PointerPressedDotNet(float x, float y)
        {
            if (_game is SudokuGame game)
                game.QueuePointerPress(x, y);
        }

        [JSInvokable]
        public void PointerMovedDotNet(float x, float y)
        {
            if (_game is SudokuGame game)
                game.MovePointer(x, y);
        }
    }
}
