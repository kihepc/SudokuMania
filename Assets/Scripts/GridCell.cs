using UnityEngine;
using UnityEngine.UI;

public class GridCell : MonoBehaviour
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

    // Подсветка фона ячейки голубым (true) или сброс в белый (false)
    public void SetHighlight(bool highlight)
    {
        if (_backgroundImage != null)
        {
            _backgroundImage.color = highlight ? new Color(0.824f, 0.961f, 1.0f, 1.0f) : Color.white;
        }
    }
}