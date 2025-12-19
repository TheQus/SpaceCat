using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace SpaceCat.ECS
{
    public abstract class Component { }

    public class InventoryComponent : Component
    {
        public string[] Slots = new string[27]; // Основной инвентарь
        public string[] Hotbar = new string[9]; // Хотбар
        public int SelectedSlot = 0;
        public bool IsOpen = false;

        public void AddItem(string id)
        {
            // Сначала пытаемся положить в хотбар
            for (int i = 0; i < Hotbar.Length; i++)
                if (Hotbar[i] == null) { Hotbar[i] = id; return; }

            // Если хотбар полон, кладем в инвентарь
            for (int i = 0; i < Slots.Length; i++)
                if (Slots[i] == null) { Slots[i] = id; return; }
        }

        public void TryCraftBigStone()
        {
            int count = 0;
            foreach (var item in Hotbar) if (item == "stone_small") count++;
            foreach (var item in Slots) if (item == "stone_small") count++;

            if (count >= 4)
            {
                RemoveItems("stone_small", 4);
                AddItem("stone_large");
            }
        }

        private void RemoveItems(string id, int count)
        {
            int removed = 0;
            for (int i = 0; i < Hotbar.Length && removed < count; i++)
                if (Hotbar[i] == id) { Hotbar[i] = null; removed++; }
            for (int i = 0; i < Slots.Length && removed < count; i++)
                if (Slots[i] == id) { Slots[i] = null; removed++; }
        }
    }
}