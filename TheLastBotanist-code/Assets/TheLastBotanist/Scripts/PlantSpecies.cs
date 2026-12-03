using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Опис виду рослини: потреби у воді та світлі, швидкість росту, кольори.
    /// Значення підібрані так, щоб у демо рослина ставала дорослою приблизно за 0,5–1 хв.
    /// </summary>
    public class PlantSpecies
    {
        public PlantType Type;
        public string Name;
        public string ShortName;
        public string Needs;
        public float StageDuration;  // секунд "хороших умов" на одну стадію
        public float WaterDrain;     // скільки води (0..1) рослина випиває за секунду
        public float MinLight;       // мінімальне освітлення для росту (0..1)
        public float MinWater;       // мінімальний рівень води для росту (0..1)
        public Color LeafColor;
        public Color FlowerColor;
        public Color SeedColor;

        static readonly PlantSpecies[] all =
        {
            new PlantSpecies
            {
                Type = PlantType.Common, Name = "Польова ромашка", ShortName = "звич.",
                Needs = "Помірний полив, звичайні умови",
                StageDuration = 10f, WaterDrain = 1f / 40f, MinLight = 0.2f, MinWater = 0.01f,
                LeafColor = new Color(0.40f, 0.72f, 0.30f), FlowerColor = new Color(0.97f, 0.97f, 0.92f),
                SeedColor = new Color(0.95f, 0.95f, 0.85f)
            },
            new PlantSpecies
            {
                Type = PlantType.MoistureLoving, Name = "Болотяний аїр", ShortName = "волог.",
                Needs = "Частий полив (вода витрачається вдвічі швидше)",
                StageDuration = 12f, WaterDrain = 1f / 18f, MinLight = 0.2f, MinWater = 0.01f,
                LeafColor = new Color(0.20f, 0.62f, 0.52f), FlowerColor = new Color(0.40f, 0.60f, 0.98f),
                SeedColor = new Color(0.35f, 0.65f, 1.00f)
            },
            new PlantSpecies
            {
                Type = PlantType.LightLoving, Name = "Сонцецвіт", ShortName = "світл.",
                Needs = "Яскраве світло: сонячна грядка і день",
                StageDuration = 12f, WaterDrain = 1f / 40f, MinLight = 0.75f, MinWater = 0.01f,
                LeafColor = new Color(0.62f, 0.78f, 0.22f), FlowerColor = new Color(1.00f, 0.78f, 0.15f),
                SeedColor = new Color(1.00f, 0.80f, 0.20f)
            },
            new PlantSpecies
            {
                Type = PlantType.Rare, Name = "Срібна орхідея", ShortName = "рідк.",
                Needs = "Комбінація умов: вода > 35% і достатньо світла",
                StageDuration = 15f, WaterDrain = 1f / 28f, MinLight = 0.45f, MinWater = 0.35f,
                LeafColor = new Color(0.55f, 0.72f, 0.62f), FlowerColor = new Color(0.78f, 0.45f, 0.95f),
                SeedColor = new Color(0.80f, 0.50f, 1.00f)
            },
        };

        public static int Count => all.Length;
        public static PlantSpecies Get(PlantType type) => all[(int)type];

        public static string StageName(GrowthStage stage)
        {
            switch (stage)
            {
                case GrowthStage.Seed: return "Насіння";
                case GrowthStage.Sprout: return "Паросток";
                case GrowthStage.Young: return "Молода рослина";
                default: return "Доросла рослина";
            }
        }
    }
}
