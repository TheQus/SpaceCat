using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace SpaceCat.World
{
    public class Chunk
    {
        public Point Coordinate { get; }
        public List<Vector2> Stones { get; } = new List<Vector2>();
        public static int Size = 512;

        public Chunk(Point coord)
        {
            Coordinate = coord;
            Random rand = new Random(coord.X * 31337 ^ coord.Y * 1337);

            // Шанс появления кучки камней в чанке (20%)
            if (rand.NextDouble() < 0.2)
            {
                int stoneCount = rand.Next(3, 7);
                for (int i = 0; i < stoneCount; i++)
                {
                    Stones.Add(new Vector2(
                        coord.X * Size + rand.Next(32, Size - 32),
                        coord.Y * Size + rand.Next(32, Size - 32)
                    ));
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D tex)
        {
            // Трава (заполняем чанк тайлами)
            for (int x = 0; x < Size; x += 32)
            {
                for (int y = 0; y < Size; y += 32)
                {
                    spriteBatch.Draw(tex,
                        new Vector2(Coordinate.X * Size + x, Coordinate.Y * Size + y),
                        null, Color.DarkGreen, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.0f);
                }
            }

            // Камни
            foreach (var stone in Stones)
            {
                float depth = MathHelper.Clamp((stone.Y + 10000) / 20000f, 0.01f, 0.9f);
                spriteBatch.Draw(tex, stone, null, Color.Gray, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, depth);
            }
        }
    }
}