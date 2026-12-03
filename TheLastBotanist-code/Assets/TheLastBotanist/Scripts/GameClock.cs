using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Ігровий час і зміна дня та ночі. 1 реальна секунда = 6 ігрових хвилин (доба = 4 хв).</summary>
    public class GameClock
    {
        public const float GameMinutesPerSecond = 6f;
        public const float NightLight = 0.3f;

        public int Day = 1;
        public float Minutes = 7 * 60f;

        public void Tick(float dt)
        {
            Minutes += dt * GameMinutesPerSecond;
            while (Minutes >= 1440f)
            {
                Minutes -= 1440f;
                Day++;
            }
        }

        /// <summary>Рівень денного світла 0.3 (ніч) .. 1 (день).</summary>
        public float Daylight
        {
            get
            {
                float h = Minutes / 60f;
                if (h >= 7f && h < 19f) return 1f;
                if (h >= 21f || h < 5f) return NightLight;
                if (h >= 19f) return Mathf.Lerp(1f, NightLight, (h - 19f) / 2f);
                return Mathf.Lerp(NightLight, 1f, (h - 5f) / 2f);
            }
        }

        public bool IsNight => Daylight < 0.65f;

        public string TimeText
        {
            get
            {
                int total = Mathf.FloorToInt(Minutes);
                return $"День {Day}, {total / 60:00}:{total % 60:00}";
            }
        }
    }
}
