using UnityEngine;
using UnityEngine.EventSystems;

public class DropTarget : MonoBehaviour, IDropHandler
{
    private GridCell _gridCell; 

    private void Start()
    {
        _gridCell = GetComponent<GridCell>();
        if (_gridCell == null)
        {
            Debug.LogError("DropTarget требует наличия GridCell на том же объекте!");
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        // Получаем объект, который тянем
        GameObject draggableObject = eventData.pointerDrag;
        if (draggableObject == null) return;

        // Нельзя класть на данную (заблокированную изначальную) ячейку
        if (_gridCell.IsGiven) return;

        DraggableNumber draggableNumber = draggableObject.GetComponent<DraggableNumber>();
        if (draggableNumber == null) return;

        int value = draggableNumber.NumberValue;

        // Проверка корректности значения
        if (value < 1 || value > 9)
        {
            Debug.LogError($"Ошибка: {draggableObject.name} имеет значение {value}. Ожидается 1-9.");
            draggableNumber.ReturnToSpawn();
            return;
        }

        // --- ИСПРАВЛЕНИЕ БАГА: Проверяем занятость ТОЛЬКО по логическому значению ячейки ---
        // Если CurrentValue не равно -1, значит в ячейке ОФИЦИАЛЬНО есть цифра.
        // При этом, если мы перетаскиваем цифру ИЗ ЭТОЙ ЖЕ ячейки и бросаем в неё же (кликнули и отпустили), 
        // то разрешаем действие (сработает проверка draggableNumber.CurrentCell == this ниже).
        if (_gridCell.CurrentValue != -1 && draggableNumber.CurrentCell != this)
        {
            // Если цифра была взята из банка, возвращаем её в банк
            if (draggableNumber.WasInBankBeforeDrag && SudokuManager.Instance != null)
            {
                SudokuManager.Instance.ReturnNumber(value);
            }

            // Отправляем цифру физически на её место спавна
            draggableNumber.ReturnToSpawn();
            return; // Прерываем выполнение метода, вставка заблокирована
        }

        // 3. ВОЗВРАТ ЯЧЕЙКИ (если перетащили с поля на другую ячейку)
        // Цифра переносится, а не возвращается в банк — ReturnNumber НЕ нужен.
        if (draggableNumber.IsPlacedOnGrid && draggableNumber.CurrentCell != null)
        {
            if (draggableNumber.CurrentCell == this) return;

            GridCell oldCell = draggableNumber.CurrentCell.GetComponent<GridCell>();
            oldCell.ClearValue();
        }

        // 5. ПРИВЯЗКА К НОВОЙ ЯЧЕЙКЕ
        draggableNumber.IsPlacedOnGrid = true;
        draggableNumber.CurrentCell = this;
        draggableNumber.MarkAsPlacedFromBank();

        // Визуально крепим объект к ячейке
        draggableObject.transform.SetParent(transform);
        draggableObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        // 6. ОБНОВЛЕНИЕ ДАННЫХ И ПРОВЕРКА ПОБЕДЫ
        _gridCell.SetValue(value);

        if (SudokuManager.Instance != null)
        {
            SudokuManager.Instance.CheckBoardValidity();
        }
    }
}