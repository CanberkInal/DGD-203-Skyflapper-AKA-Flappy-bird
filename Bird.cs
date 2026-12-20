using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    public class Bird
    {
        private const float Gravity = 900f;
        private const float FlapStrength = -280f;
        private const float MaxFallSpeed = 450f;

        private Animation flyAnimation;
        private float startY;
        private float hoverTimer;

        public Vector2 Position;
        public float Velocity;
        public float Rotation;

        public Bird(Texture2D[] frames, Vector2 startPosition)
        {
            flyAnimation = new Animation(frames, 0.1f);
            Position = startPosition;
            startY = startPosition.Y;
        }

        public Rectangle Bounds
        {
            get
            {
                Texture2D texture = flyAnimation.CurrentTexture;
                int width = texture.Width - 8;
                int height = texture.Height - 8;
                return new Rectangle((int)Position.X - width / 2, (int)Position.Y - height / 2, width, height);
            }
        }

        public void Reset()
        {
            Position.Y = startY;
            Velocity = 0f;
            Rotation = 0f;
        }

        public void Flap()
        {
            Velocity = FlapStrength;
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Velocity += Gravity * deltaTime;
            if (Velocity > MaxFallSpeed)
            {
                Velocity = MaxFallSpeed;
            }
            Position.Y += Velocity * deltaTime;

            if (Position.Y < 0)
            {
                Position.Y = 0;
                Velocity = 0;
            }

            Rotation = MathHelper.Clamp(Velocity / 400f, -0.4f, 1.4f);

            flyAnimation.Update(gameTime);
        }

        public void UpdateHover(GameTime gameTime)
        {
            hoverTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position.Y = startY + (float)Math.Sin(hoverTimer * 4f) * 6f;
            Rotation = 0f;

            flyAnimation.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Texture2D texture = flyAnimation.CurrentTexture;
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);

            spriteBatch.Draw(texture, Position, null, Color.White, Rotation, origin, 1f, SpriteEffects.None, 0f);
        }
    }
}
