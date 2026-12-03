using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Молодий ботанік: рух WASD/стрілками, пошук найближчого об'єкта для взаємодії.</summary>
    public class Player : MonoBehaviour
    {
        public const float Speed = 4.5f;
        public const float InteractRange = 1.35f;

        public Interactable Target { get; private set; }

        Rigidbody2D rb;
        SpriteRenderer sr;
        Transform visual;
        Transform marker;
        Vector2 move;
        float walkTime;
        float baseY;

        public void Init(Transform worldRoot)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var col = gameObject.AddComponent<CircleCollider2D>();
            col.radius = 0.3f;
            col.offset = new Vector2(0f, -0.2f);

            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);
            sr = visual.gameObject.AddComponent<SpriteRenderer>();
            var art = Art.GetSprite("player", 1.6f, Art.Bottom);
            if (art != null)
            {
                sr.sprite = art;
                baseY = -0.5f; // ноги персонажа на рівні нижнього краю колайдера
            }
            else
            {
                sr.sprite = SpriteFactory.Player;
            }
            visual.localPosition = new Vector3(0f, baseY, 0f);
            sr.sortingOrder = 0;

            marker = new GameObject("InteractMarker").transform;
            marker.SetParent(worldRoot, false);
            var msr = marker.gameObject.AddComponent<SpriteRenderer>();
            msr.sprite = SpriteFactory.Marker;
            msr.sortingOrder = 50;
            marker.gameObject.SetActive(false);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            bool canMove = gm != null && gm.CanControlPlayer;
            move = canMove ? GameInput.Move() : Vector2.zero;

            if (move.x > 0.01f) sr.flipX = false;
            else if (move.x < -0.01f) sr.flipX = true;

            // Проста анімація ходьби: підстрибування.
            if (move.sqrMagnitude > 0.01f)
            {
                walkTime += Time.deltaTime * 12f;
                visual.localPosition = new Vector3(0f, baseY + Mathf.Abs(Mathf.Sin(walkTime)) * 0.08f, 0f);
            }
            else
            {
                walkTime = 0f;
                visual.localPosition = new Vector3(0f, baseY, 0f);
            }

            var lp = visual.localPosition;
            visual.localPosition = new Vector3(lp.x, lp.y, transform.position.y * 0.01f);

            UpdateTarget(gm != null && gm.State == GameState.Playing);
        }

        void FixedUpdate()
        {
            rb.linearVelocity = move * Speed;
        }

        void UpdateTarget(bool active)
        {
            Target = null;
            if (active)
            {
                Vector2 p = transform.position;
                float best = InteractRange;
                foreach (var it in Interactable.All)
                {
                    if (it == null) continue;
                    float d = it.DistanceTo(p);
                    if (d < best)
                    {
                        best = d;
                        Target = it;
                    }
                }
            }

            if (marker == null) return;
            marker.gameObject.SetActive(Target != null);
            if (Target != null)
            {
                Vector3 m = Target.MarkerPosition(transform.position);
                marker.position = m + Vector3.up * (Mathf.Sin(Time.time * 5f) * 0.08f);
            }
        }

        public void TryInteract()
        {
            if (Target != null) Target.Interact(this);
        }

        public void TrySecondary()
        {
            if (Target != null) Target.SecondaryInteract(this);
        }

        public void Teleport(Vector2 pos)
        {
            transform.position = pos;
            if (rb != null)
            {
                rb.position = pos;
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}
