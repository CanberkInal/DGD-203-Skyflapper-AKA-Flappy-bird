using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // Draws the score with number pictures
    public class ScoreDisplay
    {
        private Texture2D[] digitTextures = new Texture2D[10];

        public void LoadContent(ContentManager content)
        {
            for (int i = 0; i < 10; i++)
            {
                digitTextures[i] = content.Load<Texture2D>("Sprites/Numbers/" + i);
            }
        }

        public void DrawCentered(SpriteBatch spriteBatch, int number, float y)
        {
            string text = number.ToString();

            // Find the total width first, so the score can be centered
            int totalWidth = 0;
            foreach (char c in text)
            {
                int digit = int.Parse(c.ToString());
                totalWidth += digitTextures[digit].Width;
            }

            float x = (Game1.ScreenWidth - totalWidth) / 2f;

            foreach (char c in text)
            {
                int digit = int.Parse(c.ToString());
                spriteBatch.Draw(digitTextures[digit], new Vector2(x, y), Color.White);
                x += digitTextures[digit].Width;
            }
        }
    }
}
