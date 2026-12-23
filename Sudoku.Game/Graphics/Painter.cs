using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Sudoku.Graphics
{
    public sealed class Painter
    {
        static readonly int[] FontSizes = { 12, 18, 28, 44 };

        readonly GraphicsDevice _device;
        readonly SpriteBatch _batch;
        readonly Texture2D _pixel;
        readonly SpriteFont[] _medium;
        readonly SpriteFont[] _bold;
        readonly Dictionary<int, Texture2D> _circles = new Dictionary<int, Texture2D>();

        float _scale = 1f;
        Vector2 _offset;

        public Painter(GraphicsDevice device, ContentManager content)
        {
            _device = device;
            _batch = new SpriteBatch(device);
            _pixel = new Texture2D(device, 1, 1);
            _pixel.SetData(new[] { Color.White });
            _medium = LoadFonts(content, "Medium");
            _bold = LoadFonts(content, "Bold");
        }

        public void SetTransform(float scale, Vector2 offset)
        {
            _scale = scale;
            _offset = offset;
        }

        public Vector2 ToVirtual(Vector2 screen) => (screen - _offset) / _scale;

        public void Begin() => _batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone);

        public void End() => _batch.End();

        public void FillScreen(Color color) => _batch.Draw(_pixel, _device.Viewport.Bounds, color);

        public void Fill(Rectangle area, Color color) => _batch.Draw(_pixel, ToScreen(area), color);

        public void FillRounded(Rectangle area, int radius, Color color)
        {
            Rectangle target = ToScreen(area);
            int r = Math.Min((int)Math.Round(radius * _scale), Math.Min(target.Width, target.Height) / 2);
            if (r < 1)
            {
                _batch.Draw(_pixel, target, color);
                return;
            }

            Texture2D circle = Circle(r);
            _batch.Draw(circle, new Rectangle(target.Left, target.Top, r, r), new Rectangle(0, 0, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Right - r, target.Top, r, r), new Rectangle(r, 0, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Left, target.Bottom - r, r, r), new Rectangle(0, r, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Right - r, target.Bottom - r, r, r), new Rectangle(r, r, r, r), color);
            _batch.Draw(_pixel, new Rectangle(target.Left + r, target.Top, target.Width - 2 * r, target.Height), color);
            _batch.Draw(_pixel, new Rectangle(target.Left, target.Top + r, r, target.Height - 2 * r), color);
            _batch.Draw(_pixel, new Rectangle(target.Right - r, target.Top + r, r, target.Height - 2 * r), color);
        }

        public void VerticalLine(float x, float top, float bottom, float thickness, Color color)
        {
            int width = Math.Max(1, (int)Math.Round(thickness * _scale));
            Vector2 start = ToScreen(new Vector2(x, top));
            Vector2 end = ToScreen(new Vector2(x, bottom));
            _batch.Draw(_pixel, new Rectangle((int)Math.Round(start.X) - width / 2, (int)Math.Round(start.Y),
                width, (int)Math.Round(end.Y) - (int)Math.Round(start.Y)), color);
        }

        public void HorizontalLine(float y, float left, float right, float thickness, Color color)
        {
            int height = Math.Max(1, (int)Math.Round(thickness * _scale));
            Vector2 start = ToScreen(new Vector2(left, y));
            Vector2 end = ToScreen(new Vector2(right, y));
            _batch.Draw(_pixel, new Rectangle((int)Math.Round(start.X), (int)Math.Round(start.Y) - height / 2,
                (int)Math.Round(end.X) - (int)Math.Round(start.X), height), color);
        }

        public void Text(string text, Vector2 center, float size, Color color, bool bold = false)
        {
            SpriteFont font = PickFont(size, bold, out float fontScale);
            Vector2 measured = font.MeasureString(text) * fontScale;
            Vector2 position = ToScreen(center) - measured / 2f;
            DrawText(font, text, position, fontScale, color);
        }


        void DrawText(SpriteFont font, string text, Vector2 position, float fontScale, Color color)
        {
            position = new Vector2((float)Math.Round(position.X), (float)Math.Round(position.Y));
            _batch.DrawString(font, text, position, color, 0f, Vector2.Zero, fontScale, SpriteEffects.None, 0f);
        }

        SpriteFont PickFont(float size, bool bold, out float fontScale)
        {
            SpriteFont[] fonts = bold ? _bold : _medium;
            float target = size * _scale;
            SpriteFont chosen = fonts[fonts.Length - 1];
            foreach (SpriteFont font in fonts)
            {
                if (font.LineSpacing >= target)
                {
                    chosen = font;
                    break;
                }
            }
            fontScale = target / chosen.LineSpacing;
            return chosen;
        }

        Vector2 ToScreen(Vector2 point) => point * _scale + _offset;

        Rectangle ToScreen(Rectangle area)
        {
            Vector2 start = ToScreen(new Vector2(area.Left, area.Top));
            Vector2 end = ToScreen(new Vector2(area.Right, area.Bottom));
            int x = (int)Math.Round(start.X);
            int y = (int)Math.Round(start.Y);
            return new Rectangle(x, y, (int)Math.Round(end.X) - x, (int)Math.Round(end.Y) - y);
        }

        Texture2D Circle(int radius)
        {
            if (_circles.TryGetValue(radius, out Texture2D circle))
                return circle;

            int size = radius * 2;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius));
                    pixels[y * size + x] = Color.White * MathHelper.Clamp(radius - distance + 0.5f, 0f, 1f);
                }
            }

            circle = new Texture2D(_device, size, size);
            circle.SetData(pixels);
            _circles[radius] = circle;
            return circle;
        }

        static SpriteFont[] LoadFonts(ContentManager content, string weight)
        {
            var fonts = new SpriteFont[FontSizes.Length];
            for (int i = 0; i < fonts.Length; i++)
                fonts[i] = content.Load<SpriteFont>("Fonts/" + weight + FontSizes[i]);
            return fonts;
        }
    }
}
