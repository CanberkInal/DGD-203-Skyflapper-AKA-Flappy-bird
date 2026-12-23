using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // The screen after a round, used for both winning and losing
    public class EndScreen
    {
        private Texture2D gameOverTexture;
        private Texture2D pixel;
        private SpriteFont font;

        private float titleY;
        private const float TitleTargetY = 90f;
        private const float SlideSpeed = 400f;

        public EndScreen(Texture2D gameOverTexture, Texture2D pixel, SpriteFont font)
        {
            this.gameOverTexture = gameOverTexture;
            this.pixel = pixel;
            this.font = font;
        }

        // Puts the title above the screen so it can slide down
        public void Show()
        {
            titleY = -60f;
        }

        public void Update(GameTime gameTime)
        {
            if (titleY < TitleTargetY)
            {
                titleY += SlideSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (titleY > TitleTargetY)
                {
                    titleY = TitleTargetY;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, bool playerWon, int score, int bestScore)
        {
            // Make the game behind the text darker
            spriteBatch.Draw(pixel, new Rectangle(0, 0, Game1.ScreenWidth, Game1.ScreenHeight), Color.Black * 0.4f);

            if (playerWon)
            {
                TextHelper.DrawCentered(spriteBatch, font, "YOU WIN!", titleY, Color.Gold, 1.6f);
            }
            else
            {
                float x = (Game1.ScreenWidth - gameOverTexture.Width) / 2f;
                spriteBatch.Draw(gameOverTexture, new Vector2(x, titleY), Color.White);
            }

            Rectangle box = new Rectangle((Game1.ScreenWidth - 200) / 2, 170, 200, 90);
            spriteBatch.Draw(pixel, box, new Color(222, 216, 149));
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, 3), new Color(84, 56, 71));
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Bottom - 3, box.Width, 3), new Color(84, 56, 71));

            TextHelper.DrawCentered(spriteBatch, font, "Score: " + score, 185, Color.Orange);
            TextHelper.DrawCentered(spriteBatch, font, "Best: " + bestScore, 220, Color.Orange);

            TextHelper.DrawCentered(spriteBatch, font, "SPACE / Click - Play again", 290, Color.White, 0.8f);
            TextHelper.DrawCentered(spriteBatch, font, "ESC - Main menu", 315, Color.White, 0.8f);
        }
    }
}
