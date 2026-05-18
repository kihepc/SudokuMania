using System.Collections.Generic;
using System.Linq;

public static class HumanSolver
{
    public enum Technique
    {
        None,
        NakedSingle,
        HiddenSingle,
        NakedPair,
        HiddenPair,
        Pointing,
        Claiming,
        NakedTriple,
        HiddenTriple,
        BruteForce
    }

    public static Difficulty ClassifyDifficulty(Technique highest)
    {
        return highest switch
        {
            Technique.None => Difficulty.Easy,
            Technique.NakedSingle => Difficulty.Easy,
            Technique.HiddenSingle => Difficulty.Easy,
            Technique.NakedPair => Difficulty.Medium,
            Technique.HiddenPair => Difficulty.Medium,
            Technique.Pointing => Difficulty.Medium,
            Technique.Claiming => Difficulty.Medium,
            Technique.NakedTriple => Difficulty.Medium,
            Technique.HiddenTriple => Difficulty.Medium,
            Technique.BruteForce => Difficulty.Hard,
            _ => Difficulty.Medium
        };
    }

    public static Technique RatePuzzle(int[,] puzzle)
    {
        int[,] board = SudokuEngine.CopyBoard(puzzle);
        HashSet<int>[,] candidates = InitCandidates(board);

        Technique highest = Technique.None;

        while (true)
        {
            if (IsSolved(board)) return highest;

            bool progress = false;

            foreach (var (r, c, val) in FindNakedSingles(board, candidates))
            {
                PlaceValue(board, candidates, r, c, val);
                if (highest < Technique.NakedSingle) highest = Technique.NakedSingle;
                progress = true;
            }
            if (progress) continue;

            foreach (var (r, c, val) in FindHiddenSingles(board, candidates))
            {
                PlaceValue(board, candidates, r, c, val);
                if (highest < Technique.HiddenSingle) highest = Technique.HiddenSingle;
                progress = true;
            }
            if (progress) continue;

            if (ApplyNakedPairs(candidates))
            {
                if (highest < Technique.NakedPair) highest = Technique.NakedPair;
                progress = true;
            }
            if (progress) continue;

            if (ApplyHiddenPairs(candidates))
            {
                if (highest < Technique.HiddenPair) highest = Technique.HiddenPair;
                progress = true;
            }
            if (progress) continue;

            if (ApplyPointing(candidates))
            {
                if (highest < Technique.Pointing) highest = Technique.Pointing;
                progress = true;
            }
            if (progress) continue;

            if (ApplyClaiming(candidates))
            {
                if (highest < Technique.Claiming) highest = Technique.Claiming;
                progress = true;
            }
            if (progress) continue;

            if (ApplyNakedTriples(candidates))
            {
                if (highest < Technique.NakedTriple) highest = Technique.NakedTriple;
                progress = true;
            }
            if (progress) continue;

            if (ApplyHiddenTriples(candidates))
            {
                if (highest < Technique.HiddenTriple) highest = Technique.HiddenTriple;
                progress = true;
            }
            if (progress) continue;

            return Technique.BruteForce;
        }
    }

    private static HashSet<int>[,] InitCandidates(int[,] board)
    {
        HashSet<int>[,] candidates = new HashSet<int>[9, 9];
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
            {
                candidates[r, c] = new HashSet<int>();
                if (board[r, c] == 0)
                    for (int n = 1; n <= 9; n++)
                        candidates[r, c].Add(n);
            }

        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] != 0)
                    Eliminate(candidates, r, c, board[r, c]);

        return candidates;
    }

    private static void PlaceValue(int[,] board, HashSet<int>[,] candidates, int row, int col, int val)
    {
        board[row, col] = val;
        candidates[row, col].Clear();
        Eliminate(candidates, row, col, val);
    }

    private static void Eliminate(HashSet<int>[,] candidates, int row, int col, int val)
    {
        for (int i = 0; i < 9; i++)
        {
            candidates[row, i].Remove(val);
            candidates[i, col].Remove(val);
        }
        int br = row / 3 * 3, bc = col / 3 * 3;
        for (int r = br; r < br + 3; r++)
            for (int c = bc; c < bc + 3; c++)
                candidates[r, c].Remove(val);
    }

    private static bool IsSolved(int[,] board)
    {
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] == 0) return false;
        return true;
    }

    private static List<(int, int, int)> FindNakedSingles(int[,] board, HashSet<int>[,] candidates)
    {
        var result = new List<(int, int, int)>();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r, c] == 0 && candidates[r, c].Count == 1)
                    result.Add((r, c, candidates[r, c].First()));
        return result;
    }

    private static List<(int, int, int)> FindHiddenSingles(int[,] board, HashSet<int>[,] candidates)
    {
        var result = new List<(int, int, int)>();

        for (int r = 0; r < 9; r++)
        {
            for (int n = 1; n <= 9; n++)
            {
                int count = 0, lastCol = -1;
                for (int c = 0; c < 9; c++)
                    if (board[r, c] == 0 && candidates[r, c].Contains(n))
                    {
                        count++;
                        lastCol = c;
                    }
                if (count == 1 && !result.Any(x => x.Item1 == r && x.Item2 == lastCol && x.Item3 == n))
                    result.Add((r, lastCol, n));
            }
        }

        for (int c = 0; c < 9; c++)
        {
            for (int n = 1; n <= 9; n++)
            {
                int count = 0, lastRow = -1;
                for (int r = 0; r < 9; r++)
                    if (board[r, c] == 0 && candidates[r, c].Contains(n))
                    {
                        count++;
                        lastRow = r;
                    }
                if (count == 1 && !result.Any(x => x.Item1 == lastRow && x.Item2 == c && x.Item3 == n))
                    result.Add((lastRow, c, n));
            }
        }

        for (int br = 0; br < 9; br += 3)
            for (int bc = 0; bc < 9; bc += 3)
            {
                for (int n = 1; n <= 9; n++)
                {
                    int count = 0, lastR = -1, lastC = -1;
                    for (int r = br; r < br + 3; r++)
                        for (int c = bc; c < bc + 3; c++)
                            if (board[r, c] == 0 && candidates[r, c].Contains(n))
                            {
                                count++;
                                lastR = r;
                                lastC = c;
                            }
                    if (count == 1 && !result.Any(x => x.Item1 == lastR && x.Item2 == lastC && x.Item3 == n))
                        result.Add((lastR, lastC, n));
                }
            }

        return result;
    }

    private static List<(int, int)> GetRowCells(int r)
    {
        var cells = new List<(int, int)>();
        for (int c = 0; c < 9; c++) cells.Add((r, c));
        return cells;
    }

    private static List<(int, int)> GetColCells(int c)
    {
        var cells = new List<(int, int)>();
        for (int r = 0; r < 9; r++) cells.Add((r, c));
        return cells;
    }

    private static List<(int, int)> GetBlockCells(int br, int bc)
    {
        var cells = new List<(int, int)>();
        for (int r = br; r < br + 3; r++)
            for (int c = bc; c < bc + 3; c++)
                cells.Add((r, c));
        return cells;
    }

    private static bool ApplyNakedPairs(HashSet<int>[,] candidates)
    {
        bool changed = false;
        for (int r = 0; r < 9; r++)
            if (FindAndApplyNakedPair(candidates, GetRowCells(r))) changed = true;
        for (int c = 0; c < 9; c++)
            if (FindAndApplyNakedPair(candidates, GetColCells(c))) changed = true;
        for (int br = 0; br < 9; br += 3)
            for (int bc = 0; bc < 9; bc += 3)
                if (FindAndApplyNakedPair(candidates, GetBlockCells(br, bc))) changed = true;
        return changed;
    }

    private static bool FindAndApplyNakedPair(HashSet<int>[,] candidates, List<(int, int)> cells)
    {
        for (int i = 0; i < cells.Count; i++)
        {
            var (r1, c1) = cells[i];
            if (candidates[r1, c1].Count != 2) continue;

            var pair = new HashSet<int>(candidates[r1, c1]);

            for (int j = i + 1; j < cells.Count; j++)
            {
                var (r2, c2) = cells[j];
                if (!candidates[r2, c2].SetEquals(pair)) continue;

                bool changed = false;
                for (int k = 0; k < cells.Count; k++)
                {
                    if (k == i || k == j) continue;
                    var (rk, ck) = cells[k];
                    foreach (int n in pair)
                        if (candidates[rk, ck].Remove(n))
                            changed = true;
                }
                if (changed) return true;
            }
        }
        return false;
    }

    private static bool ApplyHiddenPairs(HashSet<int>[,] candidates)
    {
        bool changed = false;
        for (int r = 0; r < 9; r++)
            if (FindAndApplyHiddenPair(candidates, GetRowCells(r))) changed = true;
        for (int c = 0; c < 9; c++)
            if (FindAndApplyHiddenPair(candidates, GetColCells(c))) changed = true;
        for (int br = 0; br < 9; br += 3)
            for (int bc = 0; bc < 9; bc += 3)
                if (FindAndApplyHiddenPair(candidates, GetBlockCells(br, bc))) changed = true;
        return changed;
    }

    private static bool FindAndApplyHiddenPair(HashSet<int>[,] candidates, List<(int, int)> cells)
    {
        Dictionary<int, List<int>> numToCellIdx = new Dictionary<int, List<int>>();
        for (int n = 1; n <= 9; n++)
            numToCellIdx[n] = new List<int>();

        for (int i = 0; i < cells.Count; i++)
        {
            var (r, c) = cells[i];
            for (int n = 1; n <= 9; n++)
                if (candidates[r, c].Contains(n))
                    numToCellIdx[n].Add(i);
        }

        for (int n1 = 1; n1 <= 9; n1++)
        {
            if (numToCellIdx[n1].Count != 2) continue;
            for (int n2 = n1 + 1; n2 <= 9; n2++)
            {
                if (numToCellIdx[n2].Count != 2) continue;
                if (numToCellIdx[n1][0] == numToCellIdx[n2][0] &&
                    numToCellIdx[n1][1] == numToCellIdx[n2][1])
                {
                    var (r1, c1) = cells[numToCellIdx[n1][0]];
                    var (r2, c2) = cells[numToCellIdx[n1][1]];
                    var pairNums = new HashSet<int> { n1, n2 };

                    bool changed = false;
                    foreach (int n in candidates[r1, c1].ToList())
                        if (!pairNums.Contains(n)) { candidates[r1, c1].Remove(n); changed = true; }
                    foreach (int n in candidates[r2, c2].ToList())
                        if (!pairNums.Contains(n)) { candidates[r2, c2].Remove(n); changed = true; }
                    if (changed) return true;
                }
            }
        }
        return false;
    }

    private static bool ApplyPointing(HashSet<int>[,] candidates)
    {
        bool changed = false;
        for (int br = 0; br < 9; br += 3)
            for (int bc = 0; bc < 9; bc += 3)
            {
                for (int n = 1; n <= 9; n++)
                {
                    var positions = new List<(int, int)>();
                    for (int r = br; r < br + 3; r++)
                        for (int c = bc; c < bc + 3; c++)
                            if (candidates[r, c].Contains(n))
                                positions.Add((r, c));

                    if (positions.Count == 0) continue;

                    if (positions.All(p => p.Item1 == positions[0].Item1))
                    {
                        int row = positions[0].Item1;
                        bool removed = false;
                        for (int c = 0; c < 9; c++)
                            if (c < bc || c >= bc + 3)
                                if (candidates[row, c].Remove(n))
                                    removed = true;
                        if (removed) changed = true;
                    }

                    if (positions.All(p => p.Item2 == positions[0].Item2))
                    {
                        int col = positions[0].Item2;
                        bool removed = false;
                        for (int r = 0; r < 9; r++)
                            if (r < br || r >= br + 3)
                                if (candidates[r, col].Remove(n))
                                    removed = true;
                        if (removed) changed = true;
                    }
                }
            }
        return changed;
    }

    private static bool ApplyClaiming(HashSet<int>[,] candidates)
    {
        bool changed = false;

        for (int r = 0; r < 9; r++)
        {
            for (int n = 1; n <= 9; n++)
            {
                var cols = new List<int>();
                for (int c = 0; c < 9; c++)
                    if (candidates[r, c].Contains(n))
                        cols.Add(c);
                if (cols.Count == 0) continue;

                int br = r / 3 * 3;
                int bcMin = cols.Min() / 3 * 3;
                int bcMax = cols.Max() / 3 * 3;
                if (bcMin == bcMax)
                {
                    int bc = bcMin;
                    bool removed = false;
                    for (int rr = br; rr < br + 3; rr++)
                        if (rr != r)
                            for (int cc = bc; cc < bc + 3; cc++)
                                if (candidates[rr, cc].Remove(n))
                                    removed = true;
                    if (removed) changed = true;
                }
            }
        }

        for (int c = 0; c < 9; c++)
        {
            for (int n = 1; n <= 9; n++)
            {
                var rows = new List<int>();
                for (int r = 0; r < 9; r++)
                    if (candidates[r, c].Contains(n))
                        rows.Add(r);
                if (rows.Count == 0) continue;

                int bc = c / 3 * 3;
                int brMin = rows.Min() / 3 * 3;
                int brMax = rows.Max() / 3 * 3;
                if (brMin == brMax)
                {
                    int br = brMin;
                    bool removed = false;
                    for (int cc = bc; cc < bc + 3; cc++)
                        if (cc != c)
                            for (int rr = br; rr < br + 3; rr++)
                                if (candidates[rr, cc].Remove(n))
                                    removed = true;
                    if (removed) changed = true;
                }
            }
        }

        return changed;
    }

    private static bool ApplyNakedTriples(HashSet<int>[,] candidates)
    {
        bool changed = false;
        for (int r = 0; r < 9; r++)
            if (FindAndApplyNakedTriple(candidates, GetRowCells(r))) changed = true;
        for (int c = 0; c < 9; c++)
            if (FindAndApplyNakedTriple(candidates, GetColCells(c))) changed = true;
        for (int br = 0; br < 9; br += 3)
            for (int bc = 0; bc < 9; bc += 3)
                if (FindAndApplyNakedTriple(candidates, GetBlockCells(br, bc))) changed = true;
        return changed;
    }

    private static bool FindAndApplyNakedTriple(HashSet<int>[,] candidates, List<(int, int)> cells)
    {
        var multi = new List<(int idx, int r, int c, List<int> cands)>();
        for (int i = 0; i < cells.Count; i++)
        {
            var (r, c) = cells[i];
            if (candidates[r, c].Count >= 2 && candidates[r, c].Count <= 3)
                multi.Add((i, r, c, candidates[r, c].ToList()));
        }
        if (multi.Count < 3) return false;

        for (int a = 0; a < multi.Count; a++)
            for (int b = a + 1; b < multi.Count; b++)
                for (int c = b + 1; c < multi.Count; c++)
                {
                    var union = new HashSet<int>();
                    foreach (int n in multi[a].cands) union.Add(n);
                    foreach (int n in multi[b].cands) union.Add(n);
                    foreach (int n in multi[c].cands) union.Add(n);

                    if (union.Count == 3)
                    {
                        bool changed = false;
                        for (int i = 0; i < cells.Count; i++)
                        {
                            if (i == multi[a].idx || i == multi[b].idx || i == multi[c].idx) continue;
                            var (cr, cc) = cells[i];
                            foreach (int n in union)
                                if (candidates[cr, cc].Remove(n))
                                    changed = true;
                        }
                        if (changed) return true;
                    }
                }
        return false;
    }

    private static bool ApplyHiddenTriples(HashSet<int>[,] candidates)
    {
        bool changed = false;
        for (int r = 0; r < 9; r++)
            if (FindAndApplyHiddenTriple(candidates, GetRowCells(r))) changed = true;
        for (int c = 0; c < 9; c++)
            if (FindAndApplyHiddenTriple(candidates, GetColCells(c))) changed = true;
        for (int br = 0; br < 9; br += 3)
            for (int bc = 0; bc < 9; bc += 3)
                if (FindAndApplyHiddenTriple(candidates, GetBlockCells(br, bc))) changed = true;
        return changed;
    }

    private static bool FindAndApplyHiddenTriple(HashSet<int>[,] candidates, List<(int, int)> cells)
    {
        Dictionary<int, List<int>> numToCells = new Dictionary<int, List<int>>();
        for (int n = 1; n <= 9; n++)
            numToCells[n] = new List<int>();
        for (int i = 0; i < cells.Count; i++)
        {
            var (r, c) = cells[i];
            for (int n = 1; n <= 9; n++)
                if (candidates[r, c].Contains(n))
                    numToCells[n].Add(i);
        }

        for (int n1 = 1; n1 <= 9; n1++)
        {
            if (numToCells[n1].Count < 2 || numToCells[n1].Count > 3) continue;
            for (int n2 = n1 + 1; n2 <= 9; n2++)
            {
                var union = new HashSet<int>(numToCells[n1]);
                union.UnionWith(numToCells[n2]);
                if (union.Count < 2 || union.Count > 3) continue;

                for (int n3 = n2 + 1; n3 <= 9; n3++)
                {
                    var allCells = new HashSet<int>(numToCells[n1]);
                    allCells.UnionWith(numToCells[n2]);
                    allCells.UnionWith(numToCells[n3]);

                    if (allCells.Count < 2 || allCells.Count > 3) continue;
                    if (numToCells[n1].Count + numToCells[n2].Count + numToCells[n3].Count > 6) continue;

                    // Check that each number appears in these cells
                    bool valid = allCells.All(idx =>
                        candidates[cells[idx].Item1, cells[idx].Item2].Contains(n1) ||
                        candidates[cells[idx].Item1, cells[idx].Item2].Contains(n2) ||
                        candidates[cells[idx].Item1, cells[idx].Item2].Contains(n3));

                    if (!valid) continue;

                    var tripleNums = new HashSet<int> { n1, n2, n3 };
                    bool changed = false;
                    foreach (int idx in allCells)
                    {
                        var (r, c) = cells[idx];
                        foreach (int n in candidates[r, c].ToList())
                            if (!tripleNums.Contains(n))
                            {
                                candidates[r, c].Remove(n);
                                changed = true;
                            }
                    }
                    if (changed) return true;
                }
            }
        }
        return false;
    }
}
