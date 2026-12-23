using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // Draws centered text with a small shadow
    public static class TextHelper
    {
        public static void DrawCentered(SpriteBatch spriteBatch, SpriteFont font, string text, float y, Color color, float scale = 1f)
        {
            Vector2 size = font.MeasureString(text) * scale;
            Vector2 position = new Vector2((Game1.ScreenWidth - size.X) / 2f, y);

            spriteBatch.DrawString(font, text, position + new Vector2(2, 2), Color.Black * 0.6f, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}
