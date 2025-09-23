using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.DirectWrite;
using System;


namespace MonoGame_Intro
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _logo;
        private Texture2D _food;
        private int xPos;
        private int yPos;
        private int _foodxPos;
        private int _foodyPos;
        private int score = 0;
        private float elapsedTime;
        private Rectangle _logoHB, _foodHB;
        private Random rnd = new Random();
        private SpriteFont _font;
        private Vector2 _fontPos = new Vector2(20,20);

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 1000;
            xPos = _graphics.PreferredBackBufferWidth / 2;
            yPos = _graphics.PreferredBackBufferHeight / 2;
            _foodxPos = rnd.Next(0, _graphics.PreferredBackBufferWidth);
            _foodyPos = rnd.Next(0, _graphics.PreferredBackBufferHeight);
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            _logo = Content.Load<Texture2D>("DVD_Logo");
            _food = Content.Load<Texture2D>("DVD_Logo");
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (Keyboard.GetState().IsKeyDown(Keys.D))
            {
                if (xPos + _logo.Width < _graphics.PreferredBackBufferWidth)
                {
                    xPos += 5;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.A))
            {
                if (xPos > 0)
                {
                    xPos -= 5;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.W))
            {
                if (yPos > 0)
                {
                    yPos -= 5;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                if (yPos + _logo.Height < _graphics.PreferredBackBufferHeight)
                {
                    yPos += 5;
                }
            }

            _logoHB = new Rectangle(xPos, yPos, _logo.Width, _logo.Height);
            _foodHB = new Rectangle(_foodxPos, _foodyPos, _food.Width, _food.Height);

            elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (elapsedTime >= 3f || _logoHB.Intersects(_foodHB))
            {
                _foodxPos = rnd.Next(0, 900);
                _foodyPos = rnd.Next(0, 900);
                score++;
                elapsedTime = 0;
            }
            _logoHB.X = xPos;
            _logoHB.Y = yPos;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.WhiteSmoke);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(_logo, _logoHB, Color.White);
            _spriteBatch.Draw(_food, _foodHB, Color.Crimson);
            _spriteBatch.DrawString(_font,$"\rScore = {score} {elapsedTime}", _fontPos, Color.Black);
            



            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
