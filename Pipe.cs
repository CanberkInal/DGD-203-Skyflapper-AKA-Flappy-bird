using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    public class Pipe
    {
        private Texture2D texture;
        private float gapCenterY;
        private float gapSize;

        public float X;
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

        public bool CollidesWith(Rectangle birdBounds)
        {
            return birdBounds.Intersects(TopBounds) || birdBounds.Intersects(BottomBounds);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, TopBounds, null, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
            spriteBatch.Draw(texture, BottomBounds, Color.White);
        }
    }
}
