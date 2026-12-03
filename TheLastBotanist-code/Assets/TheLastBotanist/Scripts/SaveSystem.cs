using System;
using UnityEngine;

namespace TheLastBotanist
{
    [Serializable]
    public class BedSave
    {
        public bool hasPlant;
        public int type;
        public int stage;
        public float growth;
        public float water;
        public float dryTime;
        public bool wilting;
        public float wiltTime;
        public bool dead;
        public bool everWatered;
        public bool seedReady;
        public float seedTimer;
    }

    [Serializable]
    public class SaveData
    {
        public float playerX;
        public float playerY;
        public int[] seeds;
        public int water;
        public int questIndex;
        public int wateredPlants;
        public bool[] grownTypes;
        public bool forestVisited;
        public bool[] notesRead;
        public bool chestLooted;
        public int day;
        public float minutes;
        public BedSave[] beds;
    }

    /// <summary>Збереження прогресу в PlayerPrefs у форматі JSON.</summary>
    public static class SaveSystem
    {
        const string Key = "TheLastBotanist_Save_v1";

        public static bool HasSave => PlayerPrefs.HasKey(Key);

        public static void Save(SaveData data)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static SaveData Load()
        {
            if (!HasSave) return null;
            try
            {
                return JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
            }
            catch (Exception e)
            {
                Debug.LogWarning("Не вдалося прочитати збереження: " + e.Message);
                return null;
            }
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
