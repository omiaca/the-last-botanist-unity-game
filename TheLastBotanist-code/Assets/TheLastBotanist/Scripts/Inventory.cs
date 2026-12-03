namespace TheLastBotanist
{
    /// <summary>Інвентар гравця: насіння чотирьох видів, вода в лійці та інструменти.</summary>
    public class Inventory
    {
        public const int MaxWater = 10;
        public const int StartWater = 6;

        public static readonly string[] Tools = { "Лопата", "Лійка", "Контейнер для насіння" };

        public readonly int[] Seeds = new int[PlantSpecies.Count];
        public int Water = StartWater;

        public int TotalSeeds
        {
            get
            {
                int sum = 0;
                foreach (int s in Seeds) sum += s;
                return sum;
            }
        }

        public void AddSeed(PlantType type, int amount = 1) => Seeds[(int)type] += amount;

        public bool TakeSeed(PlantType type)
        {
            if (Seeds[(int)type] <= 0) return false;
            Seeds[(int)type]--;
            return true;
        }

        public bool UseWater()
        {
            if (Water <= 0) return false;
            Water--;
            return true;
        }

        public void RefillWater() => Water = MaxWater;
    }
}
