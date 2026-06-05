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

        // --- ИЗМЕНЕНИЕ: ЗАПРЕТ ВСТАВКИ, ЕСЛИ ЯЧЕЙКА УЖЕ ЗАНЯТА ---
        // Проверяем, есть ли уже в ячейке какая-то цифра (по визуальным объектам или по значению в данных)
        if (transform.childCount > 0 || _gridCell.CurrentValue != -1)
        {
            // Если мы перетащили цифру из БАНКА, и в ячейке уже что-то есть — нам нужно вернуть
            // цифру на спавн. Но так как в OnBeginDrag для неё уже мог вызваться UseNumber (или уменьшиться счетчик),
            // мы проверяем, пришла ли она из банка, и возвращаем её корректно.
            // Но судя по комментарию вашего кода, UseNumber для вытесняемого числа вызывается в OnBeginDrag.
            // Поэтому просто отправляем перетаскиваемый объект назад.
            
            draggableNumber.ReturnToSpawn();
            return; // Завершаем метод, не давая перезаписать ячейку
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