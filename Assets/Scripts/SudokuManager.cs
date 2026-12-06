using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.Collections.Generic;
using TMPro;

public class SudokuManager : MonoBehaviour
{
    // Singleton для легкого доступа из других скриптов
    public static SudokuManager Instance { get; private set; }

    // Массив для хранения всех ячеек сетки
    public GridCell[] AllCells;

    // Ссылка на объект, который нужно показать при победе
    public GameObject WinPanel;

    // Массив для ссылок на 9 перетаскиваемых объектов (цифр 1-9)
    [Tooltip("Перетащите сюда 9 объектов-цифр (Number 1 до Number 9) с панели спавна. Порядок важен: 1, 2, 3, 4, 5, 6, 7, 8, 9.")]
    public GameObject[] NumberPrefabs; // Индекс 0 соответствует цифре 1.

    // Решение текущего пазла (из GameData)
    private int[,] _solutionBoard;
    
    private const int GridSize = 9; // Размер сетки 9x9

    public static event Action<int, int> OnNumberCountChanged;

    private int[] _remainingNumbers = { 9, 9, 9, 9, 9, 9, 9, 9, 9 };


    // Список подсвеченных ячеек (для очистки)
    private List<GridCell> _highlightedCells = new List<GridCell>();

    // Значение, для которого сейчас активна подсветка (-1 = подсветка неактивна)
    private int _highlightedValue = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    
    private void Start()
    {
        if(WinPanel != null) WinPanel.SetActive(false); 

        // Инициализация AllCells
        AllCells = FindObjectsByType<GridCell>(FindObjectsSortMode.None);
        
        if (AllCells.Length != GridSize * GridSize)
        {
            Debug.LogError($"Найдено {AllCells.Length} ячеек. Ожидается {GridSize * GridSize}. Убедитесь, что все ячейки имеют скрипт GridCell и его координаты Row/Column установлены.");
        }

        if (GameData.PuzzleBoard != null)
        {
            _solutionBoard = GameData.SolutionBoard;
            InitializeFromPuzzle();
            GameData.Clear(); // Очищаем доски, сложность при этом сохраняется!
        }
        else
        {
            Debug.LogError("Нет данных пазла в GameData! Сгенерируйте пазл через меню сложности.");
        }
    }

    /// <summary>
    /// Проверяет, активна ли подсветка для указанного значения.
    /// </summary>
    public bool IsHighlightedForValue(int numberValue)
    {
        return _highlightedValue == numberValue;
    }

    public void HighlightRaysForNumber(int numberValue)
    {
        ClearAllHighlights();
        _highlightedValue = numberValue;

        foreach (var cell in AllCells)
        {
            if (cell.CurrentValue == numberValue)
            {
                // Сначала подсвечиваем серые зоны (строка, столбец, блок)
                HighlightFullRow(cell.Row);
                HighlightFullColumn(cell.Column);
                HighlightBlock(cell.Row, cell.Column);

                // Потом голубым ПОВЕРХ — саму ячейку с цифрой
                cell.SetHighlightSource(true);
                _highlightedCells.Add(cell);
            }
        }
    }

    /// <summary>
    /// Подсвечивает все ячейки заданной строки.
    /// </summary>
    private void HighlightFullRow(int row)
    {
        for (int col = 0; col < GridSize; col++)
        {
            GridCell cell = GetCellAt(row, col);
            if (cell != null)
            {
                cell.SetHighlightRay(true);
                _highlightedCells.Add(cell);
            }
        }
    }

    /// <summary>
    /// Подсвечивает все ячейки заданного столбца.
    /// </summary>
    private void HighlightFullColumn(int col)
    {
        for (int row = 0; row < GridSize; row++)
        {
            GridCell cell = GetCellAt(row, col);
            if (cell != null)
            {
                cell.SetHighlightRay(true);
                _highlightedCells.Add(cell);
            }
        }
    }

    /// <summary>
    /// Подсвечивает все ячейки малого квадрата 3×3, в котором находится указанная ячейка.
    /// </summary>
    private void HighlightBlock(int row, int col)
    {
        int blockStartRow = (row / 3) * 3;
        int blockStartCol = (col / 3) * 3;

        for (int r = blockStartRow; r < blockStartRow + 3; r++)
        {
            for (int c = blockStartCol; c < blockStartCol + 3; c++)
            {
                GridCell cell = GetCellAt(r, c);
                if (cell != null)
                {
                    cell.SetHighlightRay(true);
                    _highlightedCells.Add(cell);
                }
            }
        }
    }

    /// <summary>
    /// Очищает подсветку со всех подсвеченных ячеек.
    /// </summary>
    public void ClearAllHighlights()
    {
        foreach (var cell in _highlightedCells)
        {
            if (cell != null) cell.ResetHighlight();
        }
        _highlightedCells.Clear();
        _highlightedValue = -1;
    }

    /// <summary>
    /// Пересчитывает конфликты: вставленная игроком цифра, которая повторяется
    /// в строке, столбце или блоке 3×3, получает красный фон.
    /// </summary>
    public void UpdateConflicts()
    {
        if (AllCells == null) return;

        GridCell[,] grid = new GridCell[GridSize, GridSize];
        foreach (var cell in AllCells)
        {
            if (cell.Row >= 0 && cell.Row < GridSize && cell.Column >= 0 && cell.Column < GridSize)
                grid[cell.Row, cell.Column] = cell;
        }

        foreach (var cell in AllCells)
        {
            bool conflict = false;
            int v = cell.CurrentValue;

            if (v != -1 && !cell.IsGiven)
            {
                int r = cell.Row, c = cell.Column;
                int br = (r / 3) * 3, bc = (c / 3) * 3;

                for (int i = 0; i < GridSize && !conflict; i++)
                {
                    if (i != c && grid[r, i] != null && grid[r, i].CurrentValue == v) conflict = true;
                    if (i != r && grid[i, c] != null && grid[i, c].CurrentValue == v) conflict = true;

                    int rr = br + i / 3, cc = bc + i % 3;
                    if ((rr != r || cc != c) && grid[rr, cc] != null && grid[rr, cc].CurrentValue == v) conflict = true;
                }
            }

            if (cell.IsConflict != conflict) cell.SetConflict(conflict);
        }
    }

    /// <summary>
    /// Возвращает ячейку по глобальным координатам (строка, столбец).
    /// </summary>
    private GridCell GetCellAt(int row, int col)
    {
        foreach (var cell in AllCells)
        {
            if (cell.Row == row && cell.Column == col) return cell;
        }
        return null;
    }

    /// <summary>
    /// Метод для ПОЛНОГО ПЕРЕЗАПУСКА уровня (Генерируется новая доска на той же сложности).
    /// Привязывается к кнопке сброса в GameScene через Инспектор.
    /// </summary>
    public void RestartGame()
    {
        // 1. Получаем текущую сложность
        Difficulty currentDifficulty = GameData.SelectedDifficulty;
        
        // 2. Получаем целевое количество подсказок для этой сложности
        int targetClues = DifficultyHelper.GetTargetClues(currentDifficulty);
        
        // 3. Генерируем новую головоломку и решение (используем распаковку кортежа)
        var (puzzle, solution) = SudokuEngine.GeneratePuzzle(targetClues);

        if (puzzle != null && solution != null)
        {
            // 4. Записываем новые данные в GameData
            GameData.PuzzleBoard = puzzle;
            GameData.SolutionBoard = solution;
            GameData.SelectedDifficulty = currentDifficulty; // Сохраняем ту же сложность

            Debug.Log($"[Restart] Сгенерирована новая головоломка. Сложность: {currentDifficulty}, Подсказок: {targetClues}");

            // 5. Перезагружаем текущую сцену игры
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Debug.LogError("Не удалось сгенерировать новую доску при перезапуске!");
        }
    }

    private void InitializeFromPuzzle()
    {
        int[,] puzzle = GameData.PuzzleBoard;
        int[] givenCounts = new int[9];

        foreach (var cell in AllCells)
        {
            int val = puzzle[cell.Row, cell.Column];
            if (val != 0)
            {
                cell.SetValue(val);
                cell.IsGiven = true;
                givenCounts[val - 1]++;

                SpawnNumberOnCell(cell, val, true);
            }
        }

        for (int i = 0; i < 9; i++)
        {
            int remaining = 9 - givenCounts[i];
            _remainingNumbers[i] = remaining;
            OnNumberCountChanged?.Invoke(i + 1, _remainingNumbers[i]);
            RebuildBankForDigit(i, remaining);
        }
    }

    private void RebuildBankForDigit(int digitIndex, int count)
    {
        GameObject template = NumberPrefabs[digitIndex];
        Transform slot = template.transform.parent;

        var toDestroy = new List<GameObject>();
        foreach (Transform child in slot)
        {
            if (child.gameObject == template) continue;
            if (child.GetComponent<DraggableNumber>() != null)
                toDestroy.Add(child.gameObject);
        }
        foreach (var obj in toDestroy)
            Destroy(obj);

        if (count <= 0)
        {
            template.SetActive(false);
            return;
        }

        template.SetActive(true);
        template.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        for (int i = 1; i < count; i++)
        {
            GameObject copy = Instantiate(template, slot);
            copy.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        }
    }

    private void SpawnNumberOnCell(GridCell cell, int value, bool isGiven)
    {
        int prefabIndex = value - 1;
        if (prefabIndex < 0 || prefabIndex >= GridSize) return;

        GameObject numberPrefab = NumberPrefabs[prefabIndex];
        GameObject newNumber = Instantiate(numberPrefab, cell.transform);

        var draggable = newNumber.GetComponent<DraggableNumber>();
        if (draggable != null)
            draggable.SetValue(value);

        newNumber.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        TextMeshProUGUI numberText = newNumber.GetComponentInChildren<TextMeshProUGUI>();
        if (numberText != null)
            numberText.text = value.ToString();

        if (isGiven)
        {
            if (numberText != null)
                numberText.fontStyle = FontStyles.Bold;
            Destroy(newNumber.GetComponent<DraggableNumber>());
            Destroy(newNumber.GetComponent<CanvasGroup>());
        }
    }

    public void UseNumber(int number)
    {
        int index = number - 1;
        if (index >= 0 && index < GridSize && _remainingNumbers[index] > 0)
        {
            _remainingNumbers[index]--;
            OnNumberCountChanged?.Invoke(number, _remainingNumbers[index]);
        }
    }

    public void ReturnNumber(int number)
    {
        int index = number - 1;
        if (index >= 0 && index < GridSize && _remainingNumbers[index] < GridSize)
        {
            _remainingNumbers[index]++;
            OnNumberCountChanged?.Invoke(number, _remainingNumbers[index]);
        }
    }

    public int GetRemainingCount(int number)
    {
        int index = number - 1;
        if (index >= 0 && index < GridSize) return _remainingNumbers[index];
        return 0;
    }

    public void CheckBoardValidity()
    {
        if (AllCells.Any(cell => cell.CurrentValue == -1))
        {
            return; 
        }

        int[,] currentBoard = GetCurrentBoardState();
        
        if (IsBoardValid(currentBoard))
        {
            EndGame(true);
        }
    }

    private int[,] GetCurrentBoardState()
    {
        int[,] board = new int[GridSize, GridSize];
        
        foreach (var cell in AllCells)
        {
            if (cell.Row >= 0 && cell.Row < GridSize && cell.Column >= 0 && cell.Column < GridSize)
            {
                board[cell.Row, cell.Column] = cell.CurrentValue;
            }
            else
            {
                Debug.LogError($"Неверные координаты для ячейки {cell.name}: Row={cell.Row}, Column={cell.Column}");
            }
        }
        return board;
    }
    
    private bool IsBoardValid(int[,] board)
    {
        for (int i = 0; i < GridSize; i++)
        {
            if (!IsRowValid(board, i) || !IsColumnValid(board, i))
            {
                return false;
            }
        }
        for (int row = 0; row < GridSize; row += 3)
        {
            for (int col = 0; col < GridSize; col += 3)
            {
                if (!IsBlockValid(board, row, col))
                {
                    return false;
                }
            }
        }
        return true;
    }

    private bool IsRowValid(int[,] board, int row)
    {
        HashSet<int> seen = new HashSet<int>();
        for (int col = 0; col < GridSize; col++)
        {
            int value = board[row, col];
            if (value != -1)
            {
                if (seen.Contains(value)) return false; 
                seen.Add(value);
            }
        }
        return true;
    }

    private bool IsColumnValid(int[,] board, int col)
    {
        HashSet<int> seen = new HashSet<int>();
        for (int row = 0; row < GridSize; row++)
        {
            int value = board[row, col];
            if (value != -1)
            {
                if (seen.Contains(value)) return false; 
                seen.Add(value);
            }
        }
        return true;
    }

    private bool IsBlockValid(int[,] board, int startRow, int startCol)
    {
        HashSet<int> seen = new HashSet<int>();
        for (int row = startRow; row < startRow + 3; row++)
        {
            for (int col = startCol; col < startCol + 3; col++)
            {
                int value = board[row, col];
                if (value != -1)
                {
                    if (seen.Contains(value)) return false; 
                    seen.Add(value);
                }
            }
        }
        return true;
    }

    public void SolveBoard()
    {
        if (NumberPrefabs == null || NumberPrefabs.Length != GridSize)
        {
            Debug.LogError("НЕ НАЗНАЧЕНЫ перетаскиваемые объекты в поле NumberPrefabs в SudokuManager. Отмена решения.");
            return;
        }

        ClearBoardVisuals();

        foreach (var cell in AllCells)
        {
            if (cell.IsGiven) continue;

            int solutionValue = _solutionBoard[cell.Row, cell.Column];
            cell.SetValue(solutionValue);
            
            int prefabIndex = solutionValue - 1; 
            if (prefabIndex < 0 || prefabIndex >= GridSize) continue;
            
            GameObject numberPrefab = NumberPrefabs[prefabIndex]; 
            GameObject newNumber = Instantiate(numberPrefab, cell.transform);
            
            var newDraggable = newNumber.GetComponent<DraggableNumber>();
            if (newDraggable != null)
            {
                newDraggable.SetValue(solutionValue);
            }

            newNumber.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            TextMeshProUGUI numberText = newNumber.GetComponentInChildren<TextMeshProUGUI>();
            if (numberText != null)
            {
                numberText.text = solutionValue.ToString(); 
            }

            Destroy(newNumber.GetComponent<DraggableNumber>()); 
            Destroy(newNumber.GetComponent<CanvasGroup>());
        }

        EndGame(true);
    }

    private void ClearBoardVisuals()
    {
        foreach (var cell in AllCells)
        {
            if (cell.IsGiven) continue;

            cell.ClearValue(); 
            
            for (int i = cell.transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = cell.transform.GetChild(i).gameObject;
                var draggable = child.GetComponent<DraggableNumber>();
                
                if (draggable != null || (child.name.Contains("(Clone)") && !child.name.Contains("Text")))
                {
                    Destroy(child);
                }
            }
        }
    }

    private void EndGame(bool won)
    {
        if (won)
        {
            Debug.Log("Поздравляем! Вы решили Судоку!");
            if(WinPanel != null) WinPanel.SetActive(true);
        }
    }
}