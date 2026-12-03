using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Рослина на грядці. Реалізує діаграму станів з ескізного проєкту:
    /// Насіння → Паросток → Молода → Доросла; ріст лише за наявності води і світла;
    /// без поливу ріст зупиняється, потім рослина в'яне, а згодом гине.
    /// В'янення — це стан, а не стадія: полив повертає рослину до нормального росту.
    /// </summary>
    public class Plant : MonoBehaviour
    {
        public const float DryToWilt = 20f;    // скільки секунд без води до в'янення
        public const float WiltToDeath = 35f;  // скільки секунд в'янення до загибелі
        public const float SeedRegrowTime = 30f;

        public PlantSpecies Species { get; private set; }
        public PlantType Type => Species.Type;
        public GrowthStage Stage { get; private set; }
        public float Growth { get; private set; }       // секунд у поточній стадії
        public float WaterLevel { get; private set; }   // 0..1
        public float DryTime { get; private set; }
        public bool Wilting { get; private set; }
        public float WiltTime { get; private set; }
        public bool Dead { get; private set; }
        public bool EverWatered { get; private set; }
        public bool SeedReady { get; private set; }
        public float SeedTimer { get; private set; }
        public float LastLight { get; private set; }

        public float StageProgress => Stage == GrowthStage.Adult ? 1f : Mathf.Clamp01(Growth / Species.StageDuration);

        SpriteRenderer sr;
        GardenBed bed;
        string shownKey;

        public void Init(GardenBed owner, PlantType type)
        {
            bed = owner;
            Species = PlantSpecies.Get(type);
            Stage = GrowthStage.Seed;
            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = -4;
            RefreshVisual();
        }

        public void Restore(BedSave s)
        {
            Stage = (GrowthStage)Mathf.Clamp(s.stage, 0, 3);
            Growth = s.growth;
            WaterLevel = s.water;
            DryTime = s.dryTime;
            Wilting = s.wilting;
            WiltTime = s.wiltTime;
            Dead = s.dead;
            EverWatered = s.everWatered;
            SeedReady = s.seedReady;
            SeedTimer = s.seedTimer;
            RefreshVisual();
        }

        public void WriteTo(BedSave s)
        {
            s.hasPlant = true;
            s.type = (int)Type;
            s.stage = (int)Stage;
            s.growth = Growth;
            s.water = WaterLevel;
            s.dryTime = DryTime;
            s.wilting = Wilting;
            s.wiltTime = WiltTime;
            s.dead = Dead;
            s.everWatered = EverWatered;
            s.seedReady = SeedReady;
            s.seedTimer = SeedTimer;
        }

        /// <summary>Полив. Повертає true, якщо рослину полили вперше.</summary>
        public bool Water()
        {
            WaterLevel = 1f;
            DryTime = 0f;
            Wilting = false;
            WiltTime = 0f;
            bool first = !EverWatered;
            EverWatered = true;
            RefreshVisual();
            return first;
        }

        public bool TakeSeed()
        {
            if (!SeedReady) return false;
            SeedReady = false;
            SeedTimer = 0f;
            return true;
        }

        public bool HasWater => WaterLevel > Species.MinWater;
        public bool HasLight(float light) => light >= Species.MinLight;

        public PlantCondition Condition
        {
            get
            {
                if (Dead) return PlantCondition.Dead;
                if (Wilting) return PlantCondition.Wilting;
                if (!HasWater) return PlantCondition.NeedsWater;
                if (Stage == GrowthStage.Adult) return PlantCondition.Grown;
                if (!HasLight(LastLight)) return PlantCondition.NeedsLight;
                return PlantCondition.Growing;
            }
        }

        public void Tick(float dt, float light, float growthMultiplier)
        {
            LastLight = light;
            if (Dead) return;

            // Доросла рослина п'є вдвічі повільніше.
            float drain = Species.WaterDrain * (Stage == GrowthStage.Adult ? 0.5f : 1f);
            WaterLevel = Mathf.Max(0f, WaterLevel - drain * dt);

            if (WaterLevel <= 0f) DryTime += dt;
            else DryTime = 0f;

            if (Wilting)
            {
                WiltTime += dt;
                if (WiltTime >= WiltToDeath)
                {
                    Dead = true;
                    SeedReady = false;
                    RefreshVisual();
                    GameManager.Instance.OnPlantDied(bed);
                    return;
                }
            }
            else if (DryTime >= DryToWilt)
            {
                Wilting = true;
                WiltTime = 0f;
                RefreshVisual();
                GameManager.Instance.OnPlantWilting(bed);
            }

            if (Wilting) return;

            if (Stage < GrowthStage.Adult)
            {
                if (HasWater && HasLight(light))
                {
                    Growth += dt * growthMultiplier;
                    if (Growth >= Species.StageDuration)
                    {
                        Growth = 0f;
                        Stage++;
                        if (Stage == GrowthStage.Adult) SeedReady = true;
                        RefreshVisual();
                        GameManager.Instance.OnPlantStageChanged(bed);
                    }
                }
            }
            else if (!SeedReady && HasWater)
            {
                SeedTimer += dt * growthMultiplier;
                if (SeedTimer >= SeedRegrowTime)
                {
                    SeedReady = true;
                    SeedTimer = 0f;
                }
            }

            // Легке "дихання" дорослих рослин.
            if (Stage == GrowthStage.Adult)
            {
                float s = 1f + Mathf.Sin(Time.time * 2f + transform.position.x) * 0.03f;
                transform.localScale = new Vector3(s, s, 1f);
            }
        }

        void RefreshVisual()
        {
            if (sr == null) return;
            string artName = Art.PlantName(Type, Stage, Wilting, Dead);
            var art = Art.GetSprite(artName, 1.15f, Art.Bottom);
            string key = art != null ? artName : $"{Stage}_{Dead}";
            if (shownKey != key)
            {
                sr.sprite = art != null ? art : SpriteFactory.Plant(Type, Stage, Dead);
                shownKey = key;
            }
            if (art != null)
                sr.color = Dead ? new Color(0.55f, 0.50f, 0.45f) : Color.white;
            else
                sr.color = Dead ? Color.white : (Wilting ? new Color(0.80f, 0.62f, 0.35f) : Color.white);
            transform.localScale = Vector3.one;
        }
    }
}
