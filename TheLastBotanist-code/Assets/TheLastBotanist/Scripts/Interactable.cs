using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Базовий клас для всього, з чим гравець взаємодіє клавішею E.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();

        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        /// <summary>Відстань від гравця до об'єкта (для водойми — до найближчої клітинки води).</summary>
        public virtual float DistanceTo(Vector2 point) => Vector2.Distance(point, transform.position);

        /// <summary>Точка, над якою показується маркер-підказка.</summary>
        public virtual Vector3 MarkerPosition(Vector2 playerPos) => transform.position + Vector3.up * 0.9f;

        /// <summary>Текст підказки внизу екрана.</summary>
        public abstract string Prompt { get; }

        /// <summary>Клавіша E.</summary>
        public abstract void Interact(Player player);

        /// <summary>Клавіша F (наприклад, швидкий полив грядки).</summary>
        public virtual void SecondaryInteract(Player player) { }
    }
}
