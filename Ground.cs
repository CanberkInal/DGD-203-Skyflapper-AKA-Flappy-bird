using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // The moving ground at the bottom of the screen
    public class Ground
    {
        private Texture2D texture;
        private float scrollOffset;

        public Ground(Texture2D texture)
        {
            this.texture = texture;
        }

        public int Top
        {
            get { return Game1.ScreenHeight - texture.Height; }
        }

        public void Update(GameTime gameTime, float speed)
        {
            scrollOffset += speed * (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Start again after one picture width, so the ground looks endless
            if (scrollOffset >= texture.Width)
            {
                scrollOffset -= texture.Width;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (float x = -scrollOffset; x < Game1.ScreenWidth; x += texture.Width)
            {
                spriteBatch.Draw(texture, new Vector2(x, Top), Color.White);
            }
        }
    }
}
