using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Сховище в теплиці (стартові запаси).</summary>
    public class StorageChest : Interactable
    {
        public void Init()
        {
            var sr = gameObject.AddComponent<SpriteRenderer>();
            var art = Art.GetSprite("icon_chest", 0.95f, Art.Center);
            sr.sprite = art != null ? art : SpriteFactory.Chest;
            sr.sortingOrder = 0;
            var box = gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.8f, 0.55f);
        }

        public override string Prompt => GameManager.Instance.ChestLooted
            ? "E — сховище (порожнє)"
            : "E — відкрити сховище";

        public override void Interact(Player player) => GameManager.Instance.OpenChest();
    }
}
