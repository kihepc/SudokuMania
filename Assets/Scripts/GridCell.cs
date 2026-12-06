using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GridCell : MonoBehaviour, IPointerClickHandler
{
    // Глобальные координаты ячейки, которые нужно задать в Инспекторе
    [Tooltip("Строка ячейки (от 0 до 8)")]
    public int Row; 
    [Tooltip("Столбец ячейки (от 0 до 8)")]
    public int Column; 
    
    // Текущее значение в ячейке. -1, если ячейка пуста.
    public int CurrentValue { get; private set; } = -1;

    // Является ли ячейка данной (заблокирована, нельзя менять)
    public bool IsGiven { get; set; }

    private Image _backgroundImage;

    // Цвета фона
    private static readonly Color RayColor      = new Color(0.92f, 0.92f, 0.92f, 1.0f);
    private static readonly Color SourceColor   = new Color(0.824f, 0.961f, 1.0f, 1.0f);
    private static readonly Color ConflictColor = new Color(1.0f, 0.6f, 0.6f, 1.0f);

    // Состояния подсветки
    private bool _isRay;
    private bool _isSource;

    // Цифра в ячейке нарушает правила судоку (повтор в строке/столбце/блоке)
    public bool IsConflict { get; private set; }

    private void Awake()
    {
        _backgroundImage = GetComponent<Image>();
    }

    // Метод для обновления значения ячейки, вызывается из DropTarget.
    public void SetValue(int value)
    {
        CurrentValue = value;
        if (SudokuManager.Instance != null) SudokuManager.Instance.UpdateConflicts();
    }

    // Метод для очистки значения.
    public void ClearValue()
    {
        CurrentValue = -1;
        if (SudokuManager.Instance != null) SudokuManager.Instance.UpdateConflicts();
    }

    // Пометить ячейку как конфликтную (красный фон)
    public void SetConflict(bool conflict)
    {
        IsConflict = conflict;
        ApplyColor();
    }

    // Подсветка фона ячейки для лучей (серый)
    public void SetHighlightRay(bool highlight)
    {
        _isRay = highlight;
        ApplyColor();
    }

    // Подсветка фона ячейки для источника (цифры с совпадающим значением) — голубой
    public void SetHighlightSource(bool highlight)
    {
        _isSource = highlight;
        ApplyColor();
    }

    // Сброс подсветки (конфликт остаётся красным)
    public void ResetHighlight()
    {
        _isRay = false;
        _isSource = false;
        ApplyColor();
    }

    // Итоговый цвет: красный (конфликт) > голубой (источник) > серый (луч) > белый
    private void ApplyColor()
    {
        if (_backgroundImage == null) return;

        if (IsConflict)      _backgroundImage.color = ConflictColor;
        else if (_isSource)  _backgroundImage.color = SourceColor;
        else if (_isRay)     _backgroundImage.color = RayColor;
        else                 _backgroundImage.color = Color.white;
    }

    // Обработка клика по ячейке
    public void OnPointerClick(PointerEventData eventData)
    {
        if (CurrentValue == -1)
        {
            // Если ячейка пуста — снимаем подсветку
            if (SudokuManager.Instance != null)
            {
                SudokuManager.Instance.ClearAllHighlights();
            }
            return;
        }

        // Подсвечиваем лучи от всех ячеек с таким же значением
        if (SudokuManager.Instance != null)
        {
            // Если подсветка уже активна для этого значения — снимаем её
            // Иначе — показываем
            // Просто всегда переключаем: если кликнули на то же число — очищаем, иначе — подсвечиваем новое
            if (SudokuManager.Instance.IsHighlightedForValue(CurrentValue))
            {
                SudokuManager.Instance.ClearAllHighlights();
            }
            else
            {
                SudokuManager.Instance.HighlightRaysForNumber(CurrentValue);
            }
        }
    }
}