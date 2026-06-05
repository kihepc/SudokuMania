using UnityEngine;
using UnityEngine.SceneManagement;
using System; // Добавлено для корректной работы с типами, если Difficulty - enum

public class DifficultController : MonoBehaviour
{
    public void StartGameEasy() => GenerateAndStart(Difficulty.Easy);
    public void StartGameMedium() => GenerateAndStart(Difficulty.Medium);
    public void StartGameHard() => GenerateAndStart(Difficulty.Hard);
    public void StartGameExpert() => GenerateAndStart(Difficulty.Expert);
    public void StartGameMaster() => GenerateAndStart(Difficulty.Master);

    private void GenerateAndStart(Difficulty difficulty)
    {
        int targetClues = DifficultyHelper.GetTargetClues(difficulty);
        var (puzzle, solution) = SudokuEngine.GeneratePuzzle(targetClues);

        GameData.PuzzleBoard = puzzle;
        GameData.SolutionBoard = solution;
        GameData.SelectedDifficulty = difficulty;

        SceneManager.LoadScene("GameScene");
    }
}