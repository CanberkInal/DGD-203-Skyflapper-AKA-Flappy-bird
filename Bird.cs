using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // The player: falls with gravity and flaps up
    public class Bird
    {
        private const float Gravity = 900f;
        // Negative because Y gets smaller when going up
        private const float FlapStrength = -280f;
        private const float MaxFallSpeed = 450f;

        private Animation flyAnimation;
        private float startY;
        private float hoverSpeed = 15f;

        public Vector2 Position;
        private float Velocity;
        private float Rotation;

        public Bird(Texture2D[] frames, Vector2 startPosition)
        {
            flyAnimation = new Animation(frames, 0.1f);
            Position = startPosition;
            startY = startPosition.Y;
        }

        // Hitbox, a bit smaller than the picture so the game feels fair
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

            // Gravity changes the speed, the speed changes the position
            Velocity += Gravity * deltaTime;
            if (Velocity > MaxFallSpeed)
            {
                Velocity = MaxFallSpeed;
            }
            Position.Y += Velocity * deltaTime;

            // Do not leave the top of the screen
            if (Position.Y < 0)
            {
                Position.Y = 0;
                Velocity = 0;
            }

            // Look up when rising, look down when falling
            Rotation = Velocity / 400f;
            if (Rotation < -0.4f)
            {
                Rotation = -0.4f;
            }

            flyAnimation.Update(gameTime);
        }

        // Moves the bird slowly up and down on the menu
        public void UpdateHover(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position.Y += hoverSpeed * deltaTime;
            if (Position.Y > startY + 6f)
            {
                hoverSpeed = -15f;
            }
            else if (Position.Y < startY - 6f)
            {
                hoverSpeed = 15f;
            }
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
