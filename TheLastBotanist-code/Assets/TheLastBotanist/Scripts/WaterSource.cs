using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Водойма: набрати воду в лійку.</summary>
    public class WaterSource : Interactable
    {
        readonly List<Vector2> tiles = new List<Vector2>();

        public void AddTile(Vector2 pos) => tiles.Add(pos);

        Vector2 Nearest(Vector2 p)
        {
            Vector2 best = transform.position;
            float bestD = float.MaxValue;
            foreach (var t in tiles)
            {
                float d = (t - p).sqrMagnitude;
                if (d < bestD) { bestD = d; best = t; }
            }
            return best;
        }

        public override float DistanceTo(Vector2 point) => Vector2.Distance(point, Nearest(point));
        public override Vector3 MarkerPosition(Vector2 playerPos) => (Vector3)Nearest(playerPos) + Vector3.up * 0.8f;

        public override string Prompt => GameManager.Instance.Inventory.Water >= Inventory.MaxWater
            ? "Лійка вже повна"
            : "E — набрати воду в лійку";

        public override void Interact(Player player) => GameManager.Instance.RefillWater();
    }
}
