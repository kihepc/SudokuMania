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

    private void Awake()
    {
        _backgroundImage = GetComponent<Image>();
    }

    // Метод для обновления значения ячейки, вызывается из DropTarget.
    public void SetValue(int value)
    {
        CurrentValue = value;
    }

    // Метод для очистки значения.
    public void ClearValue()
    {
        CurrentValue = -1;
    }

    // Подсветка фона ячейки для лучей (серый)
    public void SetHighlightRay(bool highlight)
    {
        if (_backgroundImage != null)
        {
            _backgroundImage.color = highlight ? new Color(0.92f, 0.92f, 0.92f, 1.0f) : Color.white;
        }
    }

    // Подсветка фона ячейки для источника (цифры с совпадающим значением) — голубой
    public void SetHighlightSource(bool highlight)
    {
        if (_backgroundImage != null)
        {
            _backgroundImage.color = highlight ? new Color(0.824f, 0.961f, 1.0f, 1.0f) : Color.white;
        }
    }

    // Сброс цвета фона в белый
    public void ResetHighlight()
    {
        if (_backgroundImage != null)
        {
            _backgroundImage.color = Color.white;
        }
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