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

        // 1. ОЧИСТКА ПРЕДЫДУЩЕЙ ЯЧЕЙКИ (если мы перетащили число с другого места поля)
        if (draggableNumber.IsPlacedOnGrid && draggableNumber.CurrentCell != null)
        {
            // Если мы перетащили число в ТУ ЖЕ САМУЮ ячейку — ничего не делаем
            if (draggableNumber.CurrentCell == this) return;

            // Сообщаем старой ячейке (GridCell), что она теперь пуста
            draggableNumber.CurrentCell.GetComponent<GridCell>().ClearValue();
        }

        // 2. ОБРАБОТКА КОНФЛИКТА (если в целевой ячейке УЖЕ кто-то есть)
        if (transform.childCount > 0)
        {
            Transform existingChild = transform.GetChild(0);
            DraggableNumber existingDraggable = existingChild.GetComponent<DraggableNumber>();

            if (existingDraggable != null)
            {
                // Возвращаем вытесненное число в счетчик банка
                if (SudokuManager.Instance != null)
                    SudokuManager.Instance.ReturnNumber(existingDraggable.NumberValue);

                existingDraggable.ReturnToSpawn();
            }
            else
            {
                // Если там был клон от SolveBoard или что-то без скрипта — просто удаляем
                Destroy(existingChild.gameObject);
            }
        }

        // 3. СПИСЫВАНИЕ ИЗ БАНКА (только если число берется впервые из панели спавна)
        if (!draggableNumber.IsPlacedOnGrid)
        {
            if (SudokuManager.Instance != null)
                SudokuManager.Instance.UseNumber(value);
        }

        // 4. ПРИВЯЗКА К НОВОЙ ЯЧЕЙКЕ
        draggableNumber.IsPlacedOnGrid = true;
        draggableNumber.CurrentCell = this;

        // Визуально крепим объект к ячейке
        draggableObject.transform.SetParent(transform);
        draggableObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        // 5. ОБНОВЛЕНИЕ ДАННЫХ И ПРОВЕРКА ПОБЕДЫ
        _gridCell.SetValue(value);

        if (SudokuManager.Instance != null)
        {
            SudokuManager.Instance.CheckBoardValidity();
        }
    }
}