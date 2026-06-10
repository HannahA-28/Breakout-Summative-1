using Breakout_Summative.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Breakout_Summative
{
    enum Screen
    {
        Intro,
        Game,
        Win,
        Lose
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D paddleTexture;
        Texture2D ballTexture;
        Texture2D brickTexture;
        Texture2D titleTexture;
        SpriteFont spriteFont;
        SpriteFont scoreFont;
        Rectangle window;
        Paddle paddle;
        Ball ball;
        List<Brick> bricks;
        KeyboardState keyboardState;
        Screen screen;
        int score;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
            _graphics.ApplyChanges();
            score = 0;
            window = new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            bricks = new List<Brick>();
            screen = Screen.Intro;

            base.Initialize();

            paddle = new Paddle(paddleTexture, new Rectangle(50, 520, 100, 20), Vector2.Zero, Color.White);

            ball = new Ball(ballTexture, new Rectangle(10, 400, 10, 10), new Vector2(2, 2), Color.White);

            int rowX = 45;

            for (int i = 0; i < 12; i++)
            {
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 45, 50, 20), Color.Red));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 75, 50, 20), Color.Orange));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 105, 50, 20), Color.Yellow));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 135, 50, 20), Color.Green));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 165, 50, 20), Color.Blue));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 195, 50, 20), Color.Purple));



                rowX += 60;

            }


        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            paddleTexture = Content.Load<Texture2D>("Images/paddle");
            ballTexture = Content.Load<Texture2D>("Images/circle");
            brickTexture = Content.Load<Texture2D>("Images/rectangle");
            titleTexture = Content.Load<Texture2D>("Images/intro");
            scoreFont = Content.Load<SpriteFont>("Fonts/scoreFont");
            spriteFont = Content.Load<SpriteFont>("Fonts/spriteFont");


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            keyboardState = Keyboard.GetState();



            if (screen == Screen.Game)
            {
                paddle.Update(keyboardState, window);

                ball.Update(window, paddle, bricks);

                if (ball.Location.Top > window.Height)
                {
                    screen = Screen.Lose;
                }

                if (bricks.Count == 0)
                {
                    screen = Screen.Win;
                }
            }

            else if (screen == Screen.Intro)
            {
                if (keyboardState.IsKeyDown(Keys.Enter))
                {
                    screen = Screen.Game;
                }
            }

            score = 72 - bricks.Count;


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            if (screen == Screen.Intro)
            {
                _spriteBatch.Draw(titleTexture, window, Color.White);
                _spriteBatch.DrawString(scoreFont, "ENTER to start", new Vector2(30, 500), Color.White);
            }

            else if (screen == Screen.Game)
            {

                paddle.Draw(_spriteBatch);

                ball.Draw(_spriteBatch);
                foreach (Brick brick in bricks)
                {
                    brick.Draw(_spriteBatch);
                }



                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(10, 550), Color.White);
            }

            else if (screen == Screen.Lose)
            {
                _spriteBatch.DrawString(spriteFont, "GAME OVER", new Vector2(225, 200), Color.Red);
                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(330, 300), Color.White);
                _spriteBatch.DrawString(scoreFont, $"ESC to Quit", new Vector2(330, 350), Color.White);

            }

            else if (screen == Screen.Win)
            {
                _spriteBatch.Draw(brickTexture, window, Color.White);
                _spriteBatch.DrawString(spriteFont, "YOU WIN", new Vector2(240, 200), Color.CornflowerBlue);
                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(330, 300), Color.Black);
                _spriteBatch.DrawString(scoreFont, $"ESC to Quit", new Vector2(330, 350), Color.Black);

            }
            _spriteBatch.End();


            base.Draw(gameTime);
        }
    }
}
