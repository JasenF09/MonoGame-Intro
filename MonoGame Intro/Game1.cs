using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace MonoGame_Intro
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _logo;
        private Texture2D _food;
        private int xPos = 100;
        private int yPos = 100;
        private int _foodxPos;
        private int _foodyPos;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 1000;
            _foodxPos = 100;
            _foodyPos = 100;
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
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(_logo, new Rectangle(xPos,yPos,_logo.Height,_logo.Width),Color.White);
            _spriteBatch.Draw(_food, new Rectangle(_foodxPos, _foodyPos, _food.Height, _food.Width), Color.Red);


            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
