
using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonScaleEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Размер кнопки")]
    public float hoverScale = 1.06f;
    public float pressedScale = 0.96f;

    [Header("Скорость анимации")]
    public float animationSpeed = 12f;

    private Vector3 normalScale;
    private Vector3 targetScale;

    private bool isHovered;
    private bool isPressed;

    private void Awake()
    {
        normalScale = transform.localScale;
        targetScale = normalScale;
    }

    private void Update()
    {
        if (isPressed)
        {
            targetScale = normalScale * pressedScale;
        }
        else if (isHovered)
        {
            targetScale = normalScale * hoverScale;
        }
        else
        {
            targetScale = normalScale;
        }

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * animationSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }
}
