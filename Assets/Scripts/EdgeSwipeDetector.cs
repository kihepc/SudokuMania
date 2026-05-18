using UnityEngine;
using UnityEngine.EventSystems;

public class EdgeSwipeDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Настройки свайпа")]
    [Tooltip("Минимальная длина свайпа для выхода (в пикселях)")]
    public float minSwipeDistance = 100f;
    
    [Tooltip("Допустимая зона от края экрана (в пикселях)")]
    public float edgeThreshold = 40f;
    
    [Tooltip("Максимальное отклонение по вертикали, чтобы считаться горизонтальным свайпом")]
    public float maxVerticalDeviation = 50f;

    private Vector2 _startPosition;
    private bool _isSwipingFromEdge = false;
    private Camera _uiCamera;

    private void Start()
    {
        _uiCamera = Camera.main;
        // Для Screen Space - Overlay камера должна быть null
        if (GetComponentInParent<Canvas>().renderMode == RenderMode.ScreenSpaceOverlay)
            _uiCamera = null;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsNearEdge(eventData.position))
        {
            _startPosition = eventData.position;
            _isSwipingFromEdge = true;
        }
        else
        {
            _isSwipingFromEdge = false;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!_isSwipingFromEdge) return;

        Vector2 endPosition = eventData.position;
        float swipeDistance = Vector2.Distance(_startPosition, endPosition);
        float horizontalDelta = Mathf.Abs(endPosition.x - _startPosition.x);
        float verticalDelta = Mathf.Abs(endPosition.y - _startPosition.y);

        if (swipeDistance >= minSwipeDistance && 
            horizontalDelta > verticalDelta && 
            verticalDelta < maxVerticalDeviation)
        {
            ExitGame();
        }

        _isSwipingFromEdge = false;
    }

    // ✅ Исправленная проверка: используем локальные координаты
    private bool IsNearEdge(Vector2 screenPoint)
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        
        // Конвертируем экранные координаты в локальные координаты RectTransform
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, screenPoint, _uiCamera, out Vector2 localPoint))
        {
            // Получаем границы прямоугольника в локальных координатах
            Rect rect = rectTransform.rect;
            
            // Проверяем левый край: localPoint.x < edgeThreshold (относительно левого края)
            bool isNearLeft = localPoint.x < rect.xMin + edgeThreshold;
            
            // Проверяем правый край: localPoint.x > rect.xMax - edgeThreshold
            bool isNearRight = localPoint.x > rect.xMax - edgeThreshold;
            
            // Опционально: можно добавить проверку по вертикали, если нужно
            bool withinVerticalBounds = localPoint.y >= rect.yMin && localPoint.y <= rect.yMax;
            
            return withinVerticalBounds && (isNearLeft || isNearRight);
        }
        
        return false;
    }

    private void ExitGame()
    {
        Debug.Log("Выход по свайпу!");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
        Application.Quit();
#elif UNITY_IOS
        Debug.LogWarning("iOS: программный выход из приложения заблокирован.");
        // На iOS можно только свернуть приложение, но не закрыть
        // Для выхода предложите игроку сделать это вручную
#endif
    }
}