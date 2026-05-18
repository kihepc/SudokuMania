public static class GameData
{
    public static int[,] PuzzleBoard { get; set; }
    public static int[,] SolutionBoard { get; set; }
    public static Difficulty SelectedDifficulty { get; set; }

    public static void Clear()
    {
        PuzzleBoard = null;
        SolutionBoard = null;
    }
}
