public enum Difficulty
{
    Easy,
    Medium,
    Hard,
    Expert,
    Master
}

public static class DifficultyHelper
{
    public static (int minClues, int maxClues) GetClueRange(Difficulty difficulty)
    {
        return difficulty switch
        {
            Difficulty.Easy => (36, 45),
            Difficulty.Medium => (30, 35),
            Difficulty.Hard => (26, 29),
            Difficulty.Expert => (23, 25),
            Difficulty.Master => (20, 22),
            _ => (30, 35)
        };
    }

    public static int GetTargetClues(Difficulty difficulty)
    {
        var (min, max) = GetClueRange(difficulty);
        return (min + max) / 2;
    }
}
