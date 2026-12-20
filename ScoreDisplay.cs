using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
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

            int totalWidth = 0;
            foreach (char c in text)
            {
                totalWidth += digitTextures[c - '0'].Width;
            }

            float x = (Game1.ScreenWidth - totalWidth) / 2f;

            foreach (char c in text)
            {
                Texture2D digit = digitTextures[c - '0'];
                spriteBatch.Draw(digit, new Vector2(x, y), Color.White);
                x += digit.Width;
            }
        }
    }
}
