using System;
using Microsoft.Xna.Framework;
using Sudoku.Gameplay;

namespace Sudoku.UI
{
    public sealed class GameLayout
    {
        public static readonly GameLayout Landscape = CreateLandscape();
        public static readonly GameLayout Portrait = CreatePortrait();

        readonly Rectangle[] _digits = new Rectangle[Board.Size];
        readonly Rectangle[] _actions = new Rectangle[4];

        GameLayout(int width, int height, Rectangle board)
        {
            Width = width;
            Height = height;
            BoardArea = board;
        }

        public int Width { get; }

        public int Height { get; }

        public Rectangle BoardArea { get; }

        public int SpaceSize => BoardArea.Width / Board.Size;

        public Rectangle Header { get; private set; }

        public Rectangle PauseButton { get; private set; }

        public Rectangle MenuButton { get; private set; }

        public bool IsPortrait => Height > Width;

        public static GameLayout For(int screenWidth, int screenHeight) =>
            screenWidth >= screenHeight ? Landscape : Portrait;

        public Rectangle DigitButton(int digit) => _digits[digit - 1];

        public Rectangle ActionButton(int index) => _actions[index];

        public Rectangle SpaceArea(int row, int column) =>
            new Rectangle(BoardArea.X + column * SpaceSize, BoardArea.Y + row * SpaceSize, SpaceSize, SpaceSize);

        public bool TryGetSpace(Vector2 point, out int row, out int column)
        {
            row = (int)Math.Floor((point.Y - BoardArea.Y) / SpaceSize);
            column = (int)Math.Floor((point.X - BoardArea.X) / SpaceSize);
            return row >= 0 && row < Board.Size && column >= 0 && column < Board.Size;
        }

        static GameLayout CreateLandscape()
        {
            var layout = new GameLayout(1080, 720, new Rectangle(40, 40, 639, 639))
            {
                Header = new Rectangle(719, 40, 321, 112),
                PauseButton = new Rectangle(719, 627, 155, 52),
                MenuButton = new Rectangle(885, 627, 155, 52),
            };
            for (int i = 0; i < 4; i++)
                layout._actions[i] = new Rectangle(719 + i % 2 * 166, 168 + i / 2 * 63, 155, 52);
            for (int i = 0; i < Board.Size; i++)
                layout._digits[i] = new Rectangle(719 + i % 3 * 111, 302 + i / 3 * 105, 99, 94);
            return layout;
        }

        static GameLayout CreatePortrait()
        {
            var layout = new GameLayout(540, 960, new Rectangle(18, 118, 504, 504))
            {
                Header = new Rectangle(132, 22, 276, 78),
                MenuButton = new Rectangle(18, 22, 104, 78),
                PauseButton = new Rectangle(418, 22, 104, 78),
            };
            for (int i = 0; i < 4; i++)
                layout._actions[i] = new Rectangle(18 + i * 129, 640, 117, 60);
            for (int i = 0; i < Board.Size; i++)
            {
                bool firstRow = i < 5;
                int column = firstRow ? i : i - 5;
                int left = firstRow ? 18 : 70;
                layout._digits[i] = new Rectangle(left + column * 102, firstRow ? 718 : 830, 96, 100);
            }
            return layout;
        }
    }
}
