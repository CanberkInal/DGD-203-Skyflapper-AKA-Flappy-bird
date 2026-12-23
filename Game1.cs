using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FlappyBird
{
    // Main class: loads the content and switches between the screens
    public class Game1 : Game
    {
        // The game world is always 512 units high, the width depends on the monitor
        public const int ScreenHeight = 512;
        public static int ScreenWidth;

        // How many times bigger everything is drawn to fill the monitor
        private float scale;

        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private GameState currentState = GameState.MainMenu;
        private int bestScore;

        private SoundManager soundManager;
        private SaveManager saveManager;
        private ScoreDisplay scoreDisplay;
        private GameWorld gameWorld;
        private MainMenuScreen mainMenuScreen;
        private EndScreen endScreen;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);

            DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            graphics.PreferredBackBufferWidth = display.Width;
            graphics.PreferredBackBufferHeight = display.Height;
            graphics.IsFullScreen = true;
            graphics.HardwareModeSwitch = false;

            scale = display.Height / (float)ScreenHeight;
            ScreenWidth = (int)(display.Width / scale);

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Flappy Bird look-alike";
        }

        // Runs once at the start: loads files and creates all the objects
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            Texture2D background = Content.Load<Texture2D>("Sprites/background-day");
            Texture2D baseTexture = Content.Load<Texture2D>("Sprites/base");
            Texture2D pipeTexture = Content.Load<Texture2D>("Sprites/pipe-green");
            Texture2D messageTexture = Content.Load<Texture2D>("Sprites/message");
            Texture2D gameOverTexture = Content.Load<Texture2D>("Sprites/gameover");
            Texture2D[] birdFrames =
            {
                Content.Load<Texture2D>("Sprites/yellowbird-downflap"),
                Content.Load<Texture2D>("Sprites/yellowbird-midflap"),
                Content.Load<Texture2D>("Sprites/yellowbird-upflap"),
                Content.Load<Texture2D>("Sprites/yellowbird-midflap")
            };
            SpriteFont font = Content.Load<SpriteFont>("Fonts/GameFont");

            // One white pixel, stretched and colored to draw boxes
            Texture2D pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });

            soundManager = new SoundManager();
            soundManager.LoadContent(Content);

            // Read the best score from the last time the game was played
            saveManager = new SaveManager();
            bestScore = saveManager.Load();

            scoreDisplay = new ScoreDisplay();
            scoreDisplay.LoadContent(Content);

            Bird bird = new Bird(birdFrames, new Vector2(ScreenWidth / 4f, 240));
            PipeManager pipeManager = new PipeManager(pipeTexture);
            Ground ground = new Ground(baseTexture);

            gameWorld = new GameWorld(background, bird, pipeManager, ground, soundManager);
            mainMenuScreen = new MainMenuScreen(messageTexture, font);
            endScreen = new EndScreen(gameOverTexture, pixel, font);

            gameWorld.Reset();
            soundManager.PlayMusic();
        }

        // Runs every frame: updates only the current screen
        protected override void Update(GameTime gameTime)
        {
            InputHelper.Update();

            switch (currentState)
            {
                case GameState.MainMenu:
                    UpdateMainMenu(gameTime);
                    break;
                case GameState.Playing:
                    UpdatePlaying(gameTime);
                    break;
                case GameState.GameOver:
                case GameState.Win:
                    UpdateEndScreen(gameTime);
                    break;
            }

            base.Update(gameTime);
        }

        private void UpdateMainMenu(GameTime gameTime)
        {
            if (InputHelper.IsKeyPressed(Keys.Escape))
            {
                Exit();
            }

            gameWorld.UpdateMenu(gameTime);
            mainMenuScreen.Update(gameTime);

            if (InputHelper.IsFlapPressed())
            {
                StartNewGame();
            }
        }

        private void UpdatePlaying(GameTime gameTime)
        {
            gameWorld.Update(gameTime);

            if (gameWorld.IsDead)
            {
                EndRound(GameState.GameOver);
            }
            else if (gameWorld.HasWon)
            {
                EndRound(GameState.Win);
            }
        }

        private void UpdateEndScreen(GameTime gameTime)
        {
            endScreen.Update(gameTime);

            if (InputHelper.IsFlapPressed())
            {
                StartNewGame();
            }
            else if (InputHelper.IsKeyPressed(Keys.Escape))
            {
                gameWorld.Reset();
                soundManager.PlaySwoosh();
                currentState = GameState.MainMenu;
            }
        }

        private void StartNewGame()
        {
            gameWorld.Reset();
            soundManager.PlaySwoosh();
            currentState = GameState.Playing;
        }

        // Saves the best score if it was beaten and shows the end screen
        private void EndRound(GameState endState)
        {
            if (gameWorld.Score > bestScore)
            {
                bestScore = gameWorld.Score;
                saveManager.Save(bestScore);
            }

            endScreen.Show();
            currentState = endState;
        }

        // Runs every frame: draws the world first, then the text on top
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(scale));

            gameWorld.Draw(spriteBatch);

            switch (currentState)
            {
                case GameState.MainMenu:
                    mainMenuScreen.Draw(spriteBatch, bestScore);
                    break;
                case GameState.Playing:
                    scoreDisplay.DrawCentered(spriteBatch, gameWorld.Score, 30);
                    break;
                case GameState.GameOver:
                    endScreen.Draw(spriteBatch, false, gameWorld.Score, bestScore);
                    break;
                case GameState.Win:
                    endScreen.Draw(spriteBatch, true, gameWorld.Score, bestScore);
                    break;
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
