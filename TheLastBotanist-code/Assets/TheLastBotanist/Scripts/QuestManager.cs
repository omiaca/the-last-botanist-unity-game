namespace TheLastBotanist
{
    /// <summary>
    /// Сюжетні завдання та відкриття локацій (табл. 1 ескізного проєкту):
    /// 0. Посадити й полити 2 рослини        → відкривається Водойма
    /// 1. Виростити першу дорослу рослину     → відкривається Лісова зона
    /// 2. Дослідити лісову зону               → відкривається Дослідницька станція
    /// 3. Прочитати записи науковців
    /// 4. Виростити дорослі рослини 4 видів   → перемога, далі режим вільного дослідження
    /// </summary>
    public class QuestManager
    {
        public const int FinalIndex = 5;

        public int Index;
        public int WateredPlants;
        public bool[] GrownTypes = new bool[PlantSpecies.Count];
        public bool ForestVisited;

        readonly GameManager gm;

        public QuestManager(GameManager gm) => this.gm = gm;

        public void Reset()
        {
            Index = 0;
            WateredPlants = 0;
            GrownTypes = new bool[PlantSpecies.Count];
            ForestVisited = false;
        }

        public int GrownTypeCount
        {
            get
            {
                int n = 0;
                foreach (bool b in GrownTypes) if (b) n++;
                return n;
            }
        }

        public bool AnyGrown => GrownTypeCount > 0;

        public string Title
        {
            get
            {
                switch (Index)
                {
                    case 0: return $"Зберіть насіння в парку (на схід) і посадіть та полийте 2 рослини в теплиці ({System.Math.Min(WateredPlants, 2)}/2)";
                    case 1: return "Виростіть першу дорослу рослину";
                    case 2: return "Дослідіть лісову зону (на північ від теплиці)";
                    case 3: return "Знайдіть записи науковців на дослідницькій станції (на захід від лісу)";
                    case 4: return $"Відновіть центральну теплицю: виростіть дорослі рослини всіх 4 видів ({GrownTypeCount}/4)";
                    default: return "Вільне дослідження: теплицю відновлено";
                }
            }
        }

        public bool StationNoteRead => gm.NotesRead[1] || gm.NotesRead[2];

        bool IsComplete(int i)
        {
            switch (i)
            {
                case 0: return WateredPlants >= 2;
                case 1: return AnyGrown;
                case 2: return ForestVisited;
                case 3: return StationNoteRead;
                case 4: return GrownTypeCount >= PlantSpecies.Count;
                default: return false;
            }
        }

        /// <summary>Перевіряє виконання завдань (можливо кількох поспіль).</summary>
        public void Check()
        {
            while (Index < FinalIndex && IsComplete(Index))
            {
                int finished = Index;
                Index++;
                OnCompleted(finished);
            }
        }

        void OnCompleted(int finished)
        {
            switch (finished)
            {
                case 0:
                    gm.OpenGate(1, true);
                    gm.UI.Toast("Завдання виконано! Відкрито нову локацію: ВОДОЙМА (на південь). Там можна набрати воду.");
                    break;
                case 1:
                    gm.OpenGate(2, true);
                    gm.UI.Toast("Перша доросла рослина! Відкрито: ЛІСОВА ЗОНА (на північ). Там ростуть рідкісні рослини.");
                    break;
                case 2:
                    gm.OpenGate(3, true);
                    gm.UI.Toast("Відкрито: ДОСЛІДНИЦЬКА СТАНЦІЯ (на захід від лісу).");
                    break;
                case 3:
                    gm.UI.Toast("Записи знайдено. Нове завдання: відновіть теплицю.");
                    break;
                case 4:
                    gm.Win();
                    break;
            }
        }

        /// <summary>Після завантаження: відкрити ворота без повідомлень.</summary>
        public void ApplyGatesSilently()
        {
            if (Index >= 1) gm.OpenGate(1, false);
            if (Index >= 2) gm.OpenGate(2, false);
            if (Index >= 3) gm.OpenGate(3, false);
        }
    }
}
