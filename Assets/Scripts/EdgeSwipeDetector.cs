using UnityEngine;
using UnityEngine.EventSystems;

public class EdgeSwipeDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Настройки свайпа")]
    [Tooltip("Минимальное расстояние свайпа от края (в пикселях UI)")]
    public float minSwipeDistance = 50f;

    [Tooltip("Максимальное расстояние от края, где можно начать свайп (в пикселях UI)")]
    public float edgeThreshold = 30f;

    private Vector2 _startPosition;
    private bool _isSwipingFromEdge = false;
    private Camera _uiCamera;

    private void Start()
    {
        // Получаем камеру, которая рендерит UI (обычно Main Camera в URP)
        _uiCamera = Camera.main;
        if (_uiCamera == null)
        {
            Debug.LogError("Не найдена камера с тегом 'MainCamera'. Убедитесь, что у вас есть камера с этим тегом.");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Проверяем, началось ли касание близко к левому или правому краю
        RectTransform rectTransform = GetComponent<RectTransform>();
        Vector2 localPoint;
        
        // Преобразуем позицию касания в локальные координаты Canvas
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, _uiCamera, out localPoint))
        {
            float canvasWidth = rectTransform.rect.width;
            
            // Проверяем, началось ли касание у левого или правого края
            if (localPoint.x < edgeThreshold || localPoint.x > canvasWidth - edgeThreshold)
            {
                _startPosition = localPoint;
                _isSwipingFromEdge = true;
            }
            else
            {
                _isSwipingFromEdge = false;
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!_isSwipingFromEdge) return;

        RectTransform rectTransform = GetComponent<RectTransform>();
        Vector2 localPoint;
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, _uiCamera, out localPoint))
        {
            float swipeDistance = Mathf.Abs(localPoint.x - _startPosition.x);
            
            // Если свайп достаточно длинный — выходим
            if (swipeDistance >= minSwipeDistance)
            {
                ExitGame();
            }
        }

        _isSwipingFromEdge = false;
    }

    private void ExitGame()
    {
        Debug.Log("Выход по свайпу!");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}