using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Грядка в теплиці. Містить не більше однієї рослини.
    /// Сонячні грядки (верхній ряд, під скляним дахом) дають більше світла, ніж затінені.
    /// </summary>
    public class GardenBed : Interactable
    {
        public const float SunnyLight = 1f;
        public const float ShadedLight = 0.5f;

        public int Index { get; private set; }
        public bool Sunny { get; private set; }
        public Plant Plant { get; private set; }
        public bool HasPlant => Plant != null;

        SpriteRenderer soil;
        public bool HasArt { get; private set; }

        public void Init(int index, bool sunny)
        {
            Index = index;
            Sunny = sunny;
            soil = gameObject.AddComponent<SpriteRenderer>();
            var art = Art.GetSprite("bed", 1.6f, Art.Center);
            soil.sprite = art != null ? art : SpriteFactory.Bed;
            HasArt = art != null;
            soil.sortingOrder = -5;
        }

        /// <summary>Поточне освітлення грядки з урахуванням часу доби.</summary>
        public float LightLevel
        {
            get
            {
                float baseLight = Sunny ? SunnyLight : ShadedLight;
                var gm = GameManager.Instance;
                return gm != null ? baseLight * gm.Clock.Daylight : baseLight;
            }
        }

        public void PlantSeed(PlantType type)
        {
            if (HasPlant) return;
            var go = new GameObject("Plant_" + type);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = HasArt ? new Vector3(0f, -0.32f, 0f) : new Vector3(0f, 0.15f, 0f);
            Plant = go.AddComponent<Plant>();
            Plant.Init(this, type);
        }

        public void Clear()
        {
            if (Plant != null) Destroy(Plant.gameObject);
            Plant = null;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing) return;
            if (Plant != null) Plant.Tick(Time.deltaTime, LightLevel, gm.GrowthMultiplier);

            // Мокрий ґрунт темніший.
            float wet = Plant != null && !Plant.Dead ? Plant.WaterLevel : 0f;
            soil.color = Color.Lerp(Color.white, new Color(0.62f, 0.62f, 0.78f), wet);
        }

        public override string Prompt
        {
            get
            {
                if (!HasPlant) return "E — посадити насіння";
                if (Plant.Dead) return "E — оглянути   F — прибрати загиблу рослину";
                if (Plant.SeedReady) return "E — оглянути   F — полити   G — зібрати насіння";
                return "E — оглянути рослину   F — полити";
            }
        }

        public override void Interact(Player player) => GameManager.Instance.UI.OpenBed(this);

        public override void SecondaryInteract(Player player) => GameManager.Instance.BedPrimaryAction(this);
    }
}
