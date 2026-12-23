using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // The title screen
    public class MainMenuScreen
    {
        private Texture2D messageTexture;
        private SpriteFont font;
        private float blinkTimer;

        // The part of message.png that is drawn
        private Rectangle messagePart = new Rectangle(0, 80, 184, 187);

        public MainMenuScreen(Texture2D messageTexture, SpriteFont font)
        {
            this.messageTexture = messageTexture;
            this.font = font;
        }

        public void Update(GameTime gameTime)
        {
            blinkTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Draw(SpriteBatch spriteBatch, int bestScore)
        {
            TextHelper.DrawCentered(spriteBatch, font, "SKY FLAPPER", 40, Color.Yellow, 1.4f);

            float messageX = (Game1.ScreenWidth - messagePart.Width) / 2f;
            spriteBatch.Draw(messageTexture, new Vector2(messageX, 100), messagePart, Color.White);

            // Half a second visible, half a second hidden
            if ((int)(blinkTimer * 2) % 2 == 0)
            {
                TextHelper.DrawCentered(spriteBatch, font, "Press SPACE or Click", 300, Color.White);
            }

            TextHelper.DrawCentered(spriteBatch, font, "Pass " + GameWorld.WinningScore + " pipes to win!", 330, Color.White, 0.8f);
            TextHelper.DrawCentered(spriteBatch, font, "Best: " + bestScore, 355, Color.White, 0.8f);
        }
    }
}
