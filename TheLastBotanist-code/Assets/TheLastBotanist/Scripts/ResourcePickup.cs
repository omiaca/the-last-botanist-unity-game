using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Ресурс на локації (мішечок насіння). Підбирається при зіткненні з гравцем
    /// (OnTriggerEnter2D) і з'являється знову через деякий час.
    /// </summary>
    public class ResourcePickup : MonoBehaviour
    {
        public const float RespawnTime = 45f;

        public PlantType SeedType { get; private set; }
        SpriteRenderer sr;
        Collider2D col;
        float respawnTimer;
        Vector3 basePos;

        public void Init(PlantType type)
        {
            SeedType = type;
            basePos = transform.position;
            sr = gameObject.AddComponent<SpriteRenderer>();
            var art = Art.GetSprite(type == PlantType.Rare ? "icon_rareseed" : "icon_seedbag", 0.8f, Art.Center);
            sr.sprite = art != null ? art : SpriteFactory.SeedBag(type);
            if (art != null) sr.color = Art.SeedTint(type);
            sr.sortingOrder = 0;
            var box = gameObject.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.7f, 0.7f);
            col = box;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!sr.enabled) return;
            var player = other.GetComponent<Player>();
            if (player == null) return;
            sr.enabled = false;
            col.enabled = false;
            respawnTimer = RespawnTime;
            GameManager.Instance.OnSeedPicked(SeedType);
        }

        void Update()
        {
            if (sr.enabled)
            {
                transform.position = basePos + Vector3.up * (Mathf.Sin(Time.time * 3f + basePos.x) * 0.06f);
                return;
            }
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing) return;
            respawnTimer -= Time.deltaTime;
            if (respawnTimer <= 0f)
            {
                sr.enabled = true;
                col.enabled = true;
            }
        }
    }
}
