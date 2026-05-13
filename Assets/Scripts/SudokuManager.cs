using UnityEngine;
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

    // Заранее известное правильное решение для кнопки "Решить"
    private readonly int[,] _knownSolutionBoard = {
        {5, 3, 4, 6, 7, 8, 9, 1, 2},
        {6, 7, 2, 1, 9, 5, 3, 4, 8},
        {1, 9, 8, 3, 4, 2, 5, 6, 7},
        {8, 5, 9, 7, 6, 1, 4, 2, 3},
        {4, 2, 6, 8, 5, 3, 7, 9, 1},
        {7, 1, 3, 9, 2, 4, 8, 5, 6},
        {9, 6, 1, 5, 3, 7, 2, 8, 4},
        {2, 8, 7, 4, 1, 9, 6, 3, 5},
        {3, 4, 5, 2, 8, 6, 1, 7, 9}
    };
    
    private const int GridSize = 9; // Размер сетки 9x9

    public static event Action<int, int> OnNumberCountChanged;

    private int[] _remainingNumbers = { 9, 9, 9, 9, 9, 9, 9, 9, 9 };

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

    /// <summary>
    /// Проверяет, является ли текущее состояние доски правильным и полным.
    /// Вызывается из DropTarget после каждого успешного переноса цифры.
    /// </summary>
    public void CheckBoardValidity()
    {
        // 1. Проверяем, все ли ячейки заполнены.
        if (AllCells.Any(cell => cell.CurrentValue == -1))
        {
            return; 
        }

        // 2. Все заполнено, собираем состояние и проверяем его на соответствие правилам Судоку.
        int[,] currentBoard = GetCurrentBoardState();
        
        if (IsBoardValid(currentBoard))
        {
            EndGame(true);
        }
        // else - если неправильно, игра просто продолжается
    }

    /// <summary>
    /// Собирает текущее состояние доски 9x9, используя координаты Row/Column из каждой GridCell.
    /// </summary>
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

    /// <summary>
    /// Автоматически заполняет доску правильным решением.
    /// Вызывается кнопкой "Решить".
    /// </summary>
    public void SolveBoard()
    {
        if (NumberPrefabs == null || NumberPrefabs.Length != GridSize)
        {
            Debug.LogError("НЕ НАЗНАЧЕНЫ перетаскиваемые объекты в поле NumberPrefabs в SudokuManager. Отмена решения.");
            return;
        }

        // 1. Очистка доски от всех перетащенных чисел
        ClearBoardVisuals();

        // 2. Установка значений и визуальных элементов
        foreach (var cell in AllCells)
        {
            int solutionValue = _knownSolutionBoard[cell.Row, cell.Column];
            
            // Устанавливаем значение в ячейку данных
            cell.SetValue(solutionValue);
            
            // Получаем соответствующий префаб (индекс 0 = цифра 1, индекс 8 = цифра 9)
            int prefabIndex = solutionValue - 1; 
            if (prefabIndex < 0 || prefabIndex >= GridSize) continue;

            // <<< ИСПРАВЛЕНО: Объявление переменной numberPrefab >>>
            GameObject numberPrefab = NumberPrefabs[prefabIndex]; 
            
            // Создаем новый объект цифры и делаем его дочерним элементом ячейки
            GameObject newNumber = Instantiate(numberPrefab, cell.transform);
            
            var newDraggable = newNumber.GetComponent<DraggableNumber>();
            if (newDraggable != null)
            {
                // Устанавливаем значение для клонированного объекта
                newDraggable.SetValue(solutionValue);
            }

            newNumber.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            // Принудительно устанавливаем правильный текст
            TextMeshProUGUI numberText = newNumber.GetComponentInChildren<TextMeshProUGUI>();
            if (numberText != null)
            {
                numberText.text = solutionValue.ToString(); 
            }
            else
            {
                Debug.LogError($"Не найден компонент TextMeshProUGUI в клонированном объекте {newNumber.name}. Визуальное значение может быть неверным.");
            }

            // Удаляем компоненты, чтобы цифру нельзя было снова перетащить
            Destroy(newNumber.GetComponent<DraggableNumber>()); 
            Destroy(newNumber.GetComponent<CanvasGroup>());
        }

        // 3. Проверка победы (чтобы показать WinPanel)
        EndGame(true);
    }

    /// <summary>
    /// Вспомогательный метод для удаления всех DraggableNumber с поля.
    /// </summary>
    private void ClearBoardVisuals()
    {
        foreach (var cell in AllCells)
        {
            // 1. Сбросить значение данных
            cell.ClearValue(); 
            
            // 2. Удалить дочерние объекты (клоны DraggableNumber)
            for (int i = cell.transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = cell.transform.GetChild(i).gameObject;
                var draggable = child.GetComponent<DraggableNumber>();
                
                // Уничтожаем все объекты, которые были перетащены или созданы при решении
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
            
            // Здесь можно добавить логику отключения перетаскивания
        }
    }
}