using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // Creates, moves and removes all the pipes
    public class PipeManager
    {
        private const float SpawnInterval = 1.5f;
        private const float GapSize = 110f;

        private Texture2D pipeTexture;
        private List<Pipe> pipes = new List<Pipe>();
        private Random random = new Random();
        private float spawnTimer;

        public PipeManager(Texture2D pipeTexture)
        {
            this.pipeTexture = pipeTexture;
        }

        public void Reset()
        {
            pipes.Clear();
            spawnTimer = SpawnInterval;
        }

        public void Update(GameTime gameTime, float speed)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Create a new pipe every 1.5 seconds
            spawnTimer += deltaTime;
            if (spawnTimer >= SpawnInterval)
            {
                spawnTimer = 0f;
                SpawnPipe();
            }

            foreach (Pipe pipe in pipes)
            {
                pipe.Update(speed, deltaTime);
            }

            // The first pipe in the list is the oldest, remove it when it leaves the screen
            if (pipes.Count > 0 && pipes[0].X + pipes[0].Width < 0)
            {
                pipes.RemoveAt(0);
            }
        }

        // Adds a pipe at the right edge with the gap at a random height
        private void SpawnPipe()
        {
            float gapCenterY = random.Next(130, 300);
            pipes.Add(new Pipe(pipeTexture, Game1.ScreenWidth, gapCenterY, GapSize));
        }

        public bool CheckCollision(Rectangle birdBounds)
        {
            foreach (Pipe pipe in pipes)
            {
                if (pipe.CollidesWith(birdBounds))
                {
                    return true;
                }
            }
            return false;
        }

        // Counts the pipes the bird just passed, each pipe only once
        public int CountPassedPipes(float birdX)
        {
            int passed = 0;
            foreach (Pipe pipe in pipes)
            {
                if (!pipe.IsScored && pipe.X + pipe.Width < birdX)
                {
                    pipe.IsScored = true;
                    passed++;
                }
            }
            return passed;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(spriteBatch);
            }
        }
    }
}
