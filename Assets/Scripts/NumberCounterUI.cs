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
        // Проверяем, что обновление пришло именно для нашей цифры
        if (number == _numberValue && _counterText != null)
        {
            if (count <= 0)
            {
                // Если цифр 0, скрываем весь объект со счетчиком
                _counterText.gameObject.SetActive(false);
            }
            else
            {
                // Если цифры есть, включаем объект и обновляем текст
                _counterText.gameObject.SetActive(true);
                _counterText.text = count.ToString();
            }
        }
    }
}