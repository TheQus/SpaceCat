using Microsoft.Xna.Framework;

namespace SpaceCat.Core
{
    public class Camera
    {
        public Vector2 Position { get; private set; }
        public Matrix Transform { get; private set; }
        public float Smoothness = 0.1f;

        public void Follow(Vector2 target, int screenWidth, int screenHeight)
        {
            Vector2 idealPosition = new Vector2(target.X - (screenWidth / 2), target.Y - (screenHeight / 2));
            Position = Vector2.Lerp(Position, idealPosition, Smoothness);
            Transform = Matrix.CreateTranslation(-Position.X, -Position.Y, 0);
        }

        public Vector2 ScreenToWorld(Vector2 screenPos)
        {
            return Vector2.Transform(screenPos, Matrix.Invert(Transform));
        }
    }
}