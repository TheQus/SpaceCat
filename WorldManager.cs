using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System;

namespace SpaceCat.World
{
    public class WorldManager
    {
        private Texture2D _pixelTex;
        private Dictionary<Point, Chunk> _loadedChunks = new Dictionary<Point, Chunk>();
        private int _viewDistance = 2;

        public WorldManager(Texture2D texture) => _pixelTex = texture;

        public void Update(Vector2 playerPos)
        {
            int chunkX = (int)Math.Floor(playerPos.X / Chunk.Size);
            int chunkY = (int)Math.Floor(playerPos.Y / Chunk.Size);

            for (int x = chunkX - _viewDistance; x <= chunkX + _viewDistance; x++)
            {
                for (int y = chunkY - _viewDistance; y <= chunkY + _viewDistance; y++)
                {
                    Point coord = new Point(x, y);
                    if (!_loadedChunks.ContainsKey(coord))
                        _loadedChunks.Add(coord, new Chunk(coord));
                }
            }
        }

        public bool TryPickUpStone(Vector2 worldMousePos)
        {
            foreach (var chunk in _loadedChunks.Values)
            {
                for (int i = 0; i < chunk.Stones.Count; i++)
                {
                    if (Vector2.Distance(worldMousePos, chunk.Stones[i]) < 32f)
                    {
                        chunk.Stones.RemoveAt(i);
                        return true;
                    }
                }
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (var chunk in _loadedChunks.Values)
                chunk.Draw(spriteBatch, _pixelTex);
        }
    }
}