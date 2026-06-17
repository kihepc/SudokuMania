using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class DraggableNumber : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Настройки значения")]
    [Tooltip("Значение цифры (1 для Number 1, 9 для Number 9). Установите вручную в Инспекторе.")]
    public int InitialValue; 
    
    // Значение, которое будет считываться DropTarget
    public int NumberValue { get; private set; }

    // Флаг: true, если число сейчас стоит в ячейке поля
    public bool IsPlacedOnGrid { get; set; }

    // Ссылка на DropTarget ячейки, в которой сейчас лежит число
    public DropTarget CurrentCell { get; set; }

    private RectTransform _rectTransform;
    private Canvas _mainCanvas;
    private CanvasGroup _canvasGroup; 
    
    private Transform _originalParent; 
    private Transform _originalSpawnSlot; 
    private List<GridCell> _highlightedCells = new List<GridCell>();

    private void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
        _mainCanvas = GetComponentInParent<Canvas>();
        _canvasGroup = GetComponent<CanvasGroup>();
        
        // Установка фактического значения
        NumberValue = InitialValue; 
        
        // Запоминаем самый первый родительский слот (где кнопка лежит в меню спавна)
        _originalSpawnSlot = transform.parent; 

        // Проверка диапазона
        if (NumberValue < 1 || NumberValue > 9)
        {
            Debug.LogError($"Объект {gameObject.name} имеет неверное значение InitialValue ({InitialValue}). Должно быть от 1 до 9.");
        }
    }

    private bool _wasInBankBeforeDrag;
    public bool WasInBankBeforeDrag => _wasInBankBeforeDrag;
    private bool _wasPlacedFromBank;

    public void OnBeginDrag(PointerEventData eventData)
    {
        _originalParent = _rectTransform.parent;
        
        _wasInBankBeforeDrag = !IsPlacedOnGrid;
        _wasPlacedFromBank = false;
        
        if (_wasInBankBeforeDrag && SudokuManager.Instance != null)
        {
            if (SudokuManager.Instance.GetRemainingCount(NumberValue) <= 0)
            {
                eventData.pointerDrag = null;
                return;
            }
            SudokuManager.Instance.UseNumber(NumberValue);
        }
        
        // Подсвечиваем все ячейки с таким же значением
        HighlightSameNumbers();

        _rectTransform.SetParent(_mainCanvas.transform);
        _rectTransform.SetAsLastSibling(); 
        
        _canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Двигаем объект за курсором с учетом масштаба Canvas
        _rectTransform.anchoredPosition += eventData.delta / _mainCanvas.scaleFactor;
    }

    private void HighlightSameNumbers()
    {
        // Снимаем предыдущую подсветку, если вдруг осталась
        ClearHighlights();

        if (SudokuManager.Instance == null) return;

        foreach (var cell in SudokuManager.Instance.AllCells)
        {
            if (cell.CurrentValue == NumberValue)
            {
                cell.SetHighlight(true);
                _highlightedCells.Add(cell);
            }
        }
    }

    private void ClearHighlights()
    {
        foreach (var cell in _highlightedCells)
        {
            if (cell != null)
            {
                cell.SetHighlight(false);
            }
        }
        _highlightedCells.Clear();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Снимаем подсветку со всех ячеек
        ClearHighlights();

        _canvasGroup.blocksRaycasts = true;

        if (_rectTransform.parent == _mainCanvas.transform) 
        {
            if (_wasInBankBeforeDrag)
            {
                if (SudokuManager.Instance != null)
                {
                    SudokuManager.Instance.ReturnNumber(NumberValue);
                }
                _wasInBankBeforeDrag = false;
                ReturnToSpawn();
            }
            else if (IsPlacedOnGrid)
            {
                if (SudokuManager.Instance != null && !_wasPlacedFromBank)
                {
                    SudokuManager.Instance.ReturnNumber(NumberValue);
                }
                
                GridCell cell = CurrentCell.GetComponent<GridCell>();
                if (cell != null) cell.ClearValue();

                IsPlacedOnGrid = false;
                CurrentCell = null;
                _wasPlacedFromBank = false;

                ReturnToSpawn();
            }
        }
        else
        {
            _wasInBankBeforeDrag = false;
        }
    }
    
    public void ReturnToOriginalPosition()
    {
        _rectTransform.SetParent(_originalParent); 
        _rectTransform.anchoredPosition = Vector2.zero; 
    }

    public void ReturnToSpawn()
    {
        // Возвращает объект в исходный слот на панели цифр
        if (_originalSpawnSlot != null)
        {
            _rectTransform.SetParent(_originalSpawnSlot); 
            _rectTransform.anchoredPosition = Vector2.zero; 
        }
        else
        {
            Destroy(gameObject); 
        }
    }
    
    // Метод для установки значения (если нужно программно)
    public void SetValue(int value)
    {
        InitialValue = value;
        NumberValue = value;
    }
    
    public void MarkAsPlacedFromBank()
    {
        _wasPlacedFromBank = true;
    }
    
    public void ResetPlacementState()
    {
        _wasPlacedFromBank = false;
    }
}