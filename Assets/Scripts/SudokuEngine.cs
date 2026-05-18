using System;
using System.Collections.Generic;

public static class SudokuEngine
{
    private static readonly Random Rng = new Random();

    public static int[,] GenerateSolution()
    {
        int[,] board = new int[9, 9];
        for (int block = 0; block < 3; block++)
            FillBlock(board, block * 3, block * 3);
        SolveBoard(board);
        return board;
    }

    private static void FillBlock(int[,] board, int startRow, int startCol)
    {
        List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        Shuffle(nums);
        int idx = 0;
        for (int r = startRow; r < startRow + 3; r++)
            for (int c = startCol; c < startCol + 3; c++)
                board[r, c] = nums[idx++];
    }

    public static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public static bool SolveBoard(int[,] board)
    {
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] == 0)
                {
                    List<int> candidates = GetCandidates(board, r, c);
                    Shuffle(candidates);
                    foreach (int num in candidates)
                    {
                        board[r, c] = num;
                        if (SolveBoard(board)) return true;
                        board[r, c] = 0;
                    }
                    return false;
                }
        return true;
    }

    private static List<int> GetCandidates(int[,] board, int row, int col)
    {
        bool[] used = new bool[10];
        for (int i = 0; i < 9; i++)
        {
            used[board[row, i]] = true;
            used[board[i, col]] = true;
        }
        int br = row / 3 * 3, bc = col / 3 * 3;
        for (int r = br; r < br + 3; r++)
            for (int c = bc; c < bc + 3; c++)
                used[board[r, c]] = true;

        List<int> candidates = new List<int>();
        for (int n = 1; n <= 9; n++)
            if (!used[n]) candidates.Add(n);
        return candidates;
    }

    public static int CountSolutions(int[,] board, int limit = 2)
    {
        int count = 0;
        CountSolutionsRecursive(board, ref count, limit);
        return count;
    }

    private static void CountSolutionsRecursive(int[,] board, ref int count, int limit)
    {
        if (count >= limit) return;
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] == 0)
                {
                    for (int n = 1; n <= 9; n++)
                    {
                        if (IsValidPlacement(board, r, c, n))
                        {
                            board[r, c] = n;
                            CountSolutionsRecursive(board, ref count, limit);
                            board[r, c] = 0;
                            if (count >= limit) return;
                        }
                    }
                    return;
                }
        count++;
    }

    public static bool IsValidPlacement(int[,] board, int row, int col, int num)
    {
        for (int i = 0; i < 9; i++)
        {
            if (board[row, i] == num) return false;
            if (board[i, col] == num) return false;
        }
        int br = row / 3 * 3, bc = col / 3 * 3;
        for (int r = br; r < br + 3; r++)
            for (int c = bc; c < bc + 3; c++)
                if (board[r, c] == num) return false;
        return true;
    }

    public static int[,] CopyBoard(int[,] board)
    {
        int[,] copy = new int[9, 9];
        Array.Copy(board, copy, board.Length);
        return copy;
    }

    public static (int[,] puzzle, int[,] solution) GeneratePuzzle(int targetClues)
    {
        int[,] solution = GenerateSolution();
        return GeneratePuzzleFromSolution(solution, targetClues);
    }

    public static (int[,] puzzle, int[,] solution) GeneratePuzzleFromSolution(int[,] solution, int targetClues)
    {
        int[,] puzzle = CopyBoard(solution);

        List<(int, int)> cells = new List<(int, int)>();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                cells.Add((r, c));
        Shuffle(cells);

        int currentClues = 81;
        foreach (var (r, c) in cells)
        {
            if (currentClues <= targetClues) break;

            int backup = puzzle[r, c];
            puzzle[r, c] = 0;

            int[,] testBoard = CopyBoard(puzzle);
            if (CountSolutions(testBoard, 2) == 1)
            {
                currentClues--;
            }
            else
            {
                puzzle[r, c] = backup;
            }
        }

        return (puzzle, solution);
    }
}
