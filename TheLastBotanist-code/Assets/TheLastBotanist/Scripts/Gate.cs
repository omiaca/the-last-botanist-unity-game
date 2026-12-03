using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Перешкода, що закриває прохід до ще не відкритої локації.</summary>
    public class Gate : MonoBehaviour
    {
        public int Id;
        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            Destroy(gameObject); // видалення об'єкта зі сцени (як у лаб. роботі 5)
        }
    }
}
