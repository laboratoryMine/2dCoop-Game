using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class wiaghtedButtons : MonoBehaviour
{

    public string pressTag = "Purple";           // Who/what can press
    public Transform buttonVisual;
    public float pressScaleY = 0.6f;
    public float pressDuration = 0.2f;
    public Color pressColor = Color.gray;


    public UnityEvent onActive;
    public UnityEvent onInactive;

    private SpriteRenderer sr;
    private Color originalColor;
    private int pressCount = 0;
    public bool IsPressed { get; private set; }



    private void Awake()
    {
        if (buttonVisual == null) buttonVisual = transform;
        sr = buttonVisual.GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag(pressTag))
        {
            pressCount++;
            if (pressCount == 1) ActivateButton();
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag(pressTag))
        {
            pressCount--;
            if (pressCount <= 0) DeactivateButton();
        }
    }

    private void ActivateButton()
    {
        if (IsPressed) return;
        IsPressed = true;
        onActive.Invoke();
        buttonVisual.DOKill();
        buttonVisual.DOScaleY(pressScaleY, pressDuration).SetEase(Ease.OutQuad);
        if (sr != null) sr.DOColor(pressColor, pressDuration).SetEase(Ease.OutQuad);
    }

    private void DeactivateButton()
    {
        if (!IsPressed) return;
        IsPressed = false;
        onInactive.Invoke();
        buttonVisual.DOKill();
        buttonVisual.DOScaleY(1f, pressDuration).SetEase(Ease.OutQuad);
        if (sr != null) sr.DOColor(originalColor, pressDuration).SetEase(Ease.OutQuad);
    }
}
