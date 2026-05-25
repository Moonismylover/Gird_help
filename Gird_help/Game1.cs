using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;

namespace Gird_help
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // Window size
        const int WINDOW_WIDTH = 930;
        const int WINDOW_HEIGHT = 630;

        // Grid size (YOU can change this)
        int tileSize = 10;

        // Grid dimensions
        int cols;
        int rows;

        // Grid map
        int[,] grid;

        // Texture for drawing
        Texture2D pixel;

        // Mouse tracking
        MouseState mouse, previousMouse;
        KeyboardState keyboard, prevKeyboard;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);

            _graphics.PreferredBackBufferWidth = WINDOW_WIDTH;
            _graphics.PreferredBackBufferHeight = WINDOW_HEIGHT;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // Calculate grid size
            cols = WINDOW_WIDTH / tileSize;
            rows = WINDOW_HEIGHT / tileSize;

            // Create grid
            grid = new int[cols, rows];

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Create 1x1 white texture
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            previousMouse = mouse;
            prevKeyboard = keyboard;
            keyboard = Keyboard.GetState();
            mouse = Mouse.GetState();

            if (keyboard.IsKeyDown(Keys.Escape))
                Exit();

            // Mouse position -> grid position
            int gridX = mouse.X / tileSize;
            int gridY = mouse.Y / tileSize;

            // Make sure inside grid
            if (gridX >= 0 && gridX < cols &&
                gridY >= 0 && gridY < rows)
            {
                // LEFT CLICK = WALL

                // && previousMouse.LeftButton == ButtonState.Released
                if (mouse.LeftButton == ButtonState.Pressed)
                {
                    grid[gridX, gridY] = 1;
                }

                // RIGHT CLICK = BUSH
                // && previousMouse.RightButton == ButtonState.Released
                //if (mouse.RightButton == ButtonState.Pressed )
                //{
                //    grid[gridX, gridY] = 2;
                //}

                // MIDDLE CLICK = ERASE
                // && previousMouse.MiddleButton == ButtonState.Released
                if (mouse.RightButton == ButtonState.Pressed)
                {
                    grid[gridX, gridY] = 0;
                    
                }

                if (keyboard.IsKeyDown(Keys.Enter) && prevKeyboard.IsKeyUp(Keys.Enter))
                {
                    // Print grid to console
                    for (int y = 0; y < rows; y++)
                    {
                        //string line = "";
                        for (int x = 0; x < cols; x++)
                        {
                            if (grid[x, y] == 1)
                                Debug.WriteLine($"walls.Add(new Rectangle({x * tileSize}, {y * tileSize}, {tileSize}, {tileSize}));");
                            
                        }
                        
                    }
                }

            }


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();

            // Draw grid
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    Rectangle rect = new Rectangle(
                        x * tileSize,
                        y * tileSize,
                        tileSize,
                        tileSize
                    );

                    // Draw wall
                    if (grid[x, y] == 1)
                    {
                        _spriteBatch.Draw(pixel, rect, Color.DarkGray);
                    }

                    // Draw bush
                    if (grid[x, y] == 2)
                    {
                        _spriteBatch.Draw(pixel, rect, Color.Green);
                    }

                    // Draw grid border
                    DrawBorder(rect, Color.Black);
                }
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        // Draw rectangle borders
        private void DrawBorder(Rectangle rect, Color color)
        {
            int thickness = 1;

            // Top
            _spriteBatch.Draw(pixel,
                new Rectangle(rect.X, rect.Y, rect.Width, thickness),
                color);

            // Bottom
            _spriteBatch.Draw(pixel,
                new Rectangle(rect.X, rect.Bottom, rect.Width, thickness),
                color);

            // Left
            _spriteBatch.Draw(pixel,
                new Rectangle(rect.X, rect.Y, thickness, rect.Height),
                color);

            // Right
            _spriteBatch.Draw(pixel,
                new Rectangle(rect.Right, rect.Y, thickness, rect.Height),
                color);
        }
    }
}