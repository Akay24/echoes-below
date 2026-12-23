namespace EchoesBelow.Core
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Inventory,
        Cinematic,
        MissionComplete,
        OutOfOxygen
    }

    public enum GraphicsTier
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Ultra = 3
    }

    public enum ItemCategory
    {
        ResearchData,
        Equipment,
        AudioLog,
        Salvage,
        AccessCard,
        Specimen
    }
}
