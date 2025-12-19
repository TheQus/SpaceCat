using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpaceCat.Entities;
using SpaceCat.World;
using SpaceCat.Core;
using SpaceCat.ECS;

namespace SpaceCat.Core
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // Мир и камера
        private Player _player;
        private Camera _camera;
        private WorldManager _worldManager;

        // Инвентарь и UI
        private InventoryComponent _playerInventory;
        private InventoryUI _inventoryUI;
        private KeyboardState _oldState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Настройка окна
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            _graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            _camera = new Camera();
            _playerInventory = new InventoryComponent(); // Инициализация ECS компонента

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Создаем временную текстуру (белый квадрат)
            Texture2D dot = new Texture2D(GraphicsDevice, 32, 32);
            Color[] data = new Color[32 * 32];
            for (int i = 0; i < data.Length; i++) data[i] = Color.White;
            dot.SetData(data);

            _player = new Player(dot, new Vector2(0, 0));
            _worldManager = new WorldManager(dot);

            // Инициализация интерфейса
            _inventoryUI = new InventoryUI(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState newState = Keyboard.GetState();

            // 1. Выход
            if (newState.IsKeyDown(Keys.Escape)) Exit();

            // 2. Логика инвентаря (Клавиша E)
            if (newState.IsKeyDown(Keys.E) && _oldState.IsKeyUp(Keys.E))
            {
                _playerInventory.IsOpen = !_playerInventory.IsOpen;
            }

            // 3. Управление Хотбаром (1-9)
            for (int i = 0; i < 9; i++)
            {
                if (newState.IsKeyDown(Keys.D1 + i))
                {
                    _playerInventory.SelectedSlot = i;
                }
            }

            // 4. Логика игрока и мира (движение разрешено, если инвентарь закрыт)
            if (!_playerInventory.IsOpen)
            {
                _player.Update(gameTime);
                _worldManager.Update(_player.Position);
            }

            // 5. Камера всегда следит за игроком
            _camera.Follow(_player.Position, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);

            _oldState = newState;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // --- СЛОЙ 1: ИГРОВОЙ МИР (с учетом камеры) ---
            _spriteBatch.Begin(
                SpriteSortMode.FrontToBack,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                null, null, null,
                _camera.Transform
            );

            _worldManager.Draw(_spriteBatch);

            // Глубина игрока для Y-sorting
            float playerDepth = MathHelper.Clamp((_player.Position.Y + 10000) / 20000f, 0.01f, 0.9f);
            _player.Draw(_spriteBatch, playerDepth);

            _spriteBatch.End();


            // --- СЛОЙ 2: ИНТЕРФЕЙС (UI) (без камеры) ---
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);

            _inventoryUI.Draw(
                _spriteBatch,
                _playerInventory,
                GraphicsDevice.Viewport.Width,
                GraphicsDevice.Viewport.Height
            );

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}