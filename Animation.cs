using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    public class Animation
    {
        private Texture2D[] frames;
        private float timePerFrame;
        private float timer;
        private int currentFrame;

        public Animation(Texture2D[] frames, float timePerFrame)
        {
            this.frames = frames;
            this.timePerFrame = timePerFrame;
        }

        public Texture2D CurrentTexture
        {
            get { return frames[currentFrame]; }
        }

        public void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer >= timePerFrame)
            {
                timer = 0f;
                currentFrame++;

                if (currentFrame >= frames.Length)
                {
                    currentFrame = 0;
                }
            }
        }
    }
}
