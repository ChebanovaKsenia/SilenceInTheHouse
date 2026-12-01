
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class SpriteButton : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Спрайты")]
    public Sprite normalSprite;
    public Sprite hoverSprite;
    public Sprite pressedSprite;

    private Image buttonImage;
    private Button button;

    private bool isPointerOver;
    private bool isPressed;

    void Awake()
    {
        buttonImage = GetComponent<Image>();
        button = GetComponent<Button>();

        ResetButtonVisual();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        isPressed = false;

        UpdateButtonVisual();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        isPressed = false;

        UpdateButtonVisual();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;

        isPressed = true;
        UpdateButtonVisual();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        UpdateButtonVisual();
    }

    void OnDisable()
    {
        isPointerOver = false;
        isPressed = false;

        ResetButtonVisual();
    }

    void ResetButtonVisual()
    {
        if (buttonImage != null && normalSprite != null)
            buttonImage.sprite = normalSprite;
    }

    void UpdateButtonVisual()
    {
        if (buttonImage == null || button == null) return;

        if (!button.interactable || !isPointerOver)
        {
            if (normalSprite != null)
                buttonImage.sprite = normalSprite;

            return;
        }

        if (isPressed && pressedSprite != null)
        {
            buttonImage.sprite = pressedSprite;
        }
        else if (hoverSprite != null)
        {
            buttonImage.sprite = hoverSprite;
        }
        else if (normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
        }
    }
}
