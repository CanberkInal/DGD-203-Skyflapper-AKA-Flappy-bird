using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // One obstacle: a top pipe and a bottom pipe with a gap between them
    public class Pipe
    {
        private Texture2D texture;
        private float gapCenterY;
        private float gapSize;

        public float X;
        // True after the player got the point for this pipe
        public bool IsScored;

        public Pipe(Texture2D texture, float x, float gapCenterY, float gapSize)
        {
            this.texture = texture;
            X = x;
            this.gapCenterY = gapCenterY;
            this.gapSize = gapSize;
        }

        public int Width
        {
            get { return texture.Width; }
        }

        private float GapTop
        {
            get { return gapCenterY - gapSize / 2f; }
        }

        private float GapBottom
        {
            get { return gapCenterY + gapSize / 2f; }
        }

        public Rectangle TopBounds
        {
            get { return new Rectangle((int)X, (int)GapTop - texture.Height, texture.Width, texture.Height); }
        }

        public Rectangle BottomBounds
        {
            get { return new Rectangle((int)X, (int)GapBottom, texture.Width, texture.Height); }
        }

        public void Update(float speed, float deltaTime)
        {
            X -= speed * deltaTime;
        }

        // True if the bird touches the top or the bottom pipe
        public bool CollidesWith(Rectangle birdBounds)
        {
            return birdBounds.Intersects(TopBounds) || birdBounds.Intersects(BottomBounds);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // The top pipe is the same picture upside down
            spriteBatch.Draw(texture, TopBounds, null, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
            spriteBatch.Draw(texture, BottomBounds, Color.White);
        }
    }
}
