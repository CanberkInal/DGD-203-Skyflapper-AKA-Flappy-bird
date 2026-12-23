using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // Controls everything that happens during a round
    public class GameWorld
    {
        public const int WinningScore = 20;
        private const float StartSpeed = 120f;
        private const float SpeedPerPoint = 3f;

        private Texture2D background;
        private Bird bird;
        private PipeManager pipeManager;
        private Ground ground;
        private SoundManager soundManager;

        public int Score;
        public bool IsDead;
        public bool HasWon;

        public GameWorld(Texture2D background, Bird bird, PipeManager pipeManager, Ground ground, SoundManager soundManager)
        {
            this.background = background;
            this.bird = bird;
            this.pipeManager = pipeManager;
            this.ground = ground;
            this.soundManager = soundManager;
        }

        // Prepares a new round
        public void Reset()
        {
            bird.Reset();
            pipeManager.Reset();
            Score = 0;
            IsDead = false;
            HasWon = false;
        }

        // The game gets faster with every point
        private float CurrentSpeed
        {
            get { return StartSpeed + Score * SpeedPerPoint; }
        }

        public void Update(GameTime gameTime)
        {
            if (InputHelper.IsFlapPressed())
            {
                bird.Flap();
                soundManager.PlayWing();
            }

            bird.Update(gameTime);
            pipeManager.Update(gameTime, CurrentSpeed);
            ground.Update(gameTime, CurrentSpeed);

            // Give points for the pipes behind the bird
            int passed = pipeManager.CountPassedPipes(bird.Position.X);
            if (passed > 0)
            {
                Score += passed;
                soundManager.PlayPoint();

                if (Score >= WinningScore)
                {
                    HasWon = true;
                }
            }

            // The bird dies if it hits a pipe or the ground
            if (pipeManager.CheckCollision(bird.Bounds))
            {
                soundManager.PlayHit();
                soundManager.PlayDie();
                IsDead = true;
            }
            else if (bird.Bounds.Bottom >= ground.Top)
            {
                soundManager.PlayHit();
                IsDead = true;
            }
        }

        // On the menu the bird only floats, there are no pipes
        public void UpdateMenu(GameTime gameTime)
        {
            bird.UpdateHover(gameTime);
            ground.Update(gameTime, StartSpeed);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Repeat the background until the screen is full
            for (int x = 0; x < Game1.ScreenWidth; x += background.Width)
            {
                spriteBatch.Draw(background, new Vector2(x, 0), Color.White);
            }

            pipeManager.Draw(spriteBatch);
            ground.Draw(spriteBatch);
            bird.Draw(spriteBatch);
        }
    }
}
