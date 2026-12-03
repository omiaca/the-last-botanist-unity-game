using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Камера плавно слідує за гравцем. У головному меню повільно оглядає теплицю.</summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform Target;
        public Vector2 MenuCenter = new Vector2(24f, -21f);

        public void Snap()
        {
            if (Target == null) return;
            var p = Target.position;
            transform.position = new Vector3(p.x, p.y, -10f);
        }

        void LateUpdate()
        {
            Vector3 goal;
            if (Target != null)
            {
                goal = Target.position;
            }
            else
            {
                float t = Time.unscaledTime * 0.12f;
                goal = new Vector3(MenuCenter.x + Mathf.Sin(t) * 7f, MenuCenter.y + Mathf.Cos(t * 0.7f) * 3f, 0f);
            }
            goal.z = -10f;
            float k = 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime);
            transform.position = Vector3.Lerp(transform.position, goal, Target != null ? k : 0.05f);
        }
    }
}
