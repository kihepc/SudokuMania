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

        // Нельзя класть на данную (заблокированную) ячейку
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

// 3. ВОЗВРАТ ЯЧЕЙКИ (если перетащили с поля на другую ячейку)
         // Цифра переносится, а не возвращается в банк — ReturnNumber НЕ нужен.
         if (draggableNumber.IsPlacedOnGrid && draggableNumber.CurrentCell != null)
         {
             if (draggableNumber.CurrentCell == this) return;

             GridCell oldCell = draggableNumber.CurrentCell.GetComponent<GridCell>();

             oldCell.ClearValue();
         }

        // 4. ОБРАБОТКА КОНФЛИКТА (если в целевой ячейке УЖЕ кто-то есть)
        // UseNumber для вытесняемого числа НЕ вызываем — его UseNumber уже был вызван в OnBeginDrag этой цифры
        if (transform.childCount > 0)
        {
            Transform existingChild = transform.GetChild(0);
            DraggableNumber existingDraggable = existingChild.GetComponent<DraggableNumber>();

if (existingDraggable != null)
             {
                 if (existingDraggable.NumberValue == value)
                 {
                     if (draggableNumber.WasInBankBeforeDrag && SudokuManager.Instance != null)
                     {
                         SudokuManager.Instance.ReturnNumber(value);
                     }
                     draggableNumber.ReturnToSpawn();
                     return;
                 }

                 // Вытесняемая цифра другого значения — возвращаем её в банк
                 if (SudokuManager.Instance != null)
                 {
                     SudokuManager.Instance.ReturnNumber(existingDraggable.NumberValue);
                 }
                 existingDraggable.IsPlacedOnGrid = false;
                 existingDraggable.CurrentCell = null;
                 existingDraggable.ReturnToSpawn();
             }
            else
            {
                Destroy(existingChild.gameObject);
            }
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