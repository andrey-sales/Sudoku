using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku.Objects
{
    internal class Space(int row, int collumn, Texture2D texture)
    {
        public enum Color { White, Blue };
        public int Value { get; set; }
        public int Row => row;
        public int Collumn => collumn;
       
        public Vector2 Position => new(Collumn * texture.Height, (32 * 8) - Row * texture.Width);
        private Texture2D Texture => texture;

        public static void Draw(Space space,SpriteBatch sprite, Texture2D texture, SpriteFont font) {
            
        }
    }


}
