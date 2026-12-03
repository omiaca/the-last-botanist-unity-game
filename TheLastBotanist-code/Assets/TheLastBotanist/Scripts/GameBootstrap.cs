using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Запуск гри: якщо на сцені немає об'єкта з GameManager, він створюється автоматично.
    /// Тому гра стартує після натискання Play навіть у порожній сцені.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (GameManager.Instance != null) return;
            new GameObject("Game").AddComponent<GameManager>();
        }
    }
}
