using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SpaceCat.Entities
{
    public class Player
    {
        public Vector2 Position;
        public Texture2D Texture;
        public float Speed = 300f;

        public Player(Texture2D texture, Vector2 startPosition)
        {
            Texture = texture;
            Position = startPosition;
        }

        public void Update(GameTime gameTime)
        {
            var kstate = Keyboard.GetState();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (kstate.IsKeyDown(Keys.W)) Position.Y -= Speed * dt;
            if (kstate.IsKeyDown(Keys.S)) Position.Y += Speed * dt;
            if (kstate.IsKeyDown(Keys.A)) Position.X -= Speed * dt;
            if (kstate.IsKeyDown(Keys.D)) Position.X += Speed * dt;
        }

        // Теперь Draw принимает depth для 2.5D сортировки
        public void Draw(SpriteBatch spriteBatch, float depth)
        {
            // Мы используем полную версию Draw, чтобы указать слой (depth)
            spriteBatch.Draw(Texture, Position, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, depth);
        }
    }
}