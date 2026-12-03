namespace TheLastBotanist
{
    /// <summary>Стадії розвитку рослини (табл. "Правила гри", п.2).</summary>
    public enum GrowthStage
    {
        Seed = 0,    // Насіння
        Sprout = 1,  // Паросток
        Young = 2,   // Молода рослина
        Adult = 3    // Доросла рослина
    }

    /// <summary>Типи рослин (табл. 4 ескізного проєкту).</summary>
    public enum PlantType
    {
        Common = 0,         // Звичайні
        MoistureLoving = 1, // Вологолюбні
        LightLoving = 2,    // Світлолюбні
        Rare = 3            // Рідкісні
    }

    /// <summary>Поточний стан рослини (в'янення не є стадією росту).</summary>
    public enum PlantCondition
    {
        Growing,
        Grown,
        NeedsWater,
        NeedsLight,
        Wilting,
        Dead
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Victory
    }

    public enum WindowType
    {
        None,
        Inventory,
        Bed,
        Note
    }
}
