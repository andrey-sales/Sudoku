using Microsoft.Xna.Framework;

namespace Sudoku.UI
{
    public sealed class Theme
    {
        public static readonly Theme Light = new Theme
        {
            Background = new Color(238, 242, 249),
            Surface = Color.White,
            SurfaceHover = new Color(226, 234, 248),
            Text = new Color(30, 41, 59),
            MutedText = new Color(91, 105, 128),
            Accent = new Color(37, 99, 235),
            AccentHover = new Color(29, 78, 216),
            OnAccent = Color.White,
            Entry = new Color(37, 99, 235),
            Hint = new Color(4, 120, 87),
            Error = new Color(220, 38, 38),
            ErrorFill = new Color(254, 226, 226),
            Peer = new Color(236, 242, 253),
            SameDigit = new Color(191, 214, 253),
            Selected = new Color(147, 187, 252),
            ThinLine = new Color(208, 216, 229),
            ThickLine = new Color(71, 85, 105),
            Shade = new Color(15, 23, 42),
        };

        public static readonly Theme Dark = new Theme
        {
            Background = new Color(15, 23, 42),
            Surface = new Color(30, 41, 59),
            SurfaceHover = new Color(51, 65, 85),
            Text = new Color(241, 245, 249),
            MutedText = new Color(160, 174, 194),
            Accent = new Color(59, 114, 230),
            AccentHover = new Color(79, 134, 246),
            OnAccent = Color.White,
            Entry = new Color(125, 180, 255),
            Hint = new Color(74, 222, 158),
            Error = new Color(252, 129, 129),
            ErrorFill = new Color(94, 36, 46),
            Peer = new Color(38, 52, 76),
            SameDigit = new Color(45, 78, 135),
            Selected = new Color(52, 99, 184),
            ThinLine = new Color(62, 77, 100),
            ThickLine = new Color(148, 163, 184),
            Shade = new Color(2, 6, 23),
        };

        public Color Background { get; private set; }
        public Color Surface { get; private set; }
        public Color SurfaceHover { get; private set; }
        public Color Text { get; private set; }
        public Color MutedText { get; private set; }
        public Color Accent { get; private set; }
        public Color AccentHover { get; private set; }
        public Color OnAccent { get; private set; }
        public Color Entry { get; private set; }
        public Color Hint { get; private set; }
        public Color Error { get; private set; }
        public Color ErrorFill { get; private set; }
        public Color Peer { get; private set; }
        public Color SameDigit { get; private set; }
        public Color Selected { get; private set; }
        public Color ThinLine { get; private set; }
        public Color ThickLine { get; private set; }
        public Color Shade { get; private set; }
    }
}
