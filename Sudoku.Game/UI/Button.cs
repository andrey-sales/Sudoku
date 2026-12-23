using System;
using Microsoft.Xna.Framework;

namespace Sudoku.UI
{
    public sealed class Button
    {
        public Button(Rectangle bounds, string label, Action action)
        {
            Bounds = bounds;
            Label = label;
            Action = action;
        }

        public Rectangle Bounds { get; }

        public string Label { get; }

        public Action Action { get; }

        public string Detail { get; set; }

        public bool IsPrimary { get; set; }

        public bool IsEnabled { get; set; } = true;

        public float TextSize { get; set; } = 24f;

        public bool Contains(Vector2 point) => Bounds.Contains(point);
    }
}
