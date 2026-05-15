using TMPro;
using UnityEngine;

public class NumberCounterUI : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private int _numberValue; // Какую цифру отслеживаем (1-9)
    [SerializeField] private TextMeshProUGUI _counterText;

    private void OnEnable()
    {
        // Подписываемся на событие изменения количества цифр
        SudokuManager.OnNumberCountChanged += UpdateDisplay;
    }

    private void OnDisable()
    {
        // Отписываемся при выключении, чтобы избежать ошибок
        SudokuManager.OnNumberCountChanged -= UpdateDisplay;
    }

    private void Start()
    {
        // Инициализация при старте игры
        if (SudokuManager.Instance != null)
        {
            int initialCount = SudokuManager.Instance.GetRemainingCount(_numberValue);
            UpdateDisplay(_numberValue, initialCount);
        }
        else
        {
            // Если менеджер еще не готов, по умолчанию в судоку 9 цифр каждого вида
            UpdateDisplay(_numberValue, 9);
        }
    }

private void UpdateDisplay(int number, int count)
     {
         if (number != _numberValue) return;

         if (count <= 0)
         {
             gameObject.SetActive(false);
         }
         else
         {
             gameObject.SetActive(true);
             if (_counterText != null)
             {
                 _counterText.text = count.ToString();
             }
         }
     }
}