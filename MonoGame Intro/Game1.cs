using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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
        private float elapsedTime;
        Random rnd = new Random();

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 1000;
            xPos = _graphics.PreferredBackBufferWidth / 2;
            yPos = _graphics.PreferredBackBufferHeight / 2;
            _foodxPos = rnd.Next(0,_graphics.PreferredBackBufferWidth);
            _foodyPos = rnd.Next(0,_graphics.PreferredBackBufferHeight);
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
            if (Keyboard.GetState ().IsKeyDown(Keys.S))
            {
                if(yPos + _logo.Height < _graphics.PreferredBackBufferHeight)
                {
                    yPos += 5;
                }
            }

            Rectangle _logoHB = new Rectangle(xPos, yPos,_logo.Width,_logo.Height);
            Rectangle _foodHB = new Rectangle(_foodxPos,_foodyPos,_food.Width,_food.Height);

            elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (elapsedTime >= 2f)
            {
                _foodxPos = rnd.Next(0, 1000);
                _foodyPos = rnd.Next(0, 900);
                elapsedTime = 0;
            }

            if(_logoHB.Intersects(_foodHB))
            {
                _foodxPos = rnd.Next(0,1000);
                _foodyPos = rnd.Next(0,900);
                elapsedTime = 0;
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Green);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(_logo, new Rectangle(xPos,yPos,_logo.Width,_logo.Height),Color.White);
            _spriteBatch.Draw(_food, new Rectangle(_foodxPos, _foodyPos, _food.Width, _food.Height), Color.Crimson);
            


            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
