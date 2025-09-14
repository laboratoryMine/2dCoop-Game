using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class ButtonColor : MonoBehaviour
{
    public string fortag = "Purple";
    public UnityEvent onActive;
    public UnityEvent onInactive;

    [Header("Feedback")]
    public Transform buttonVisual;        // Assign the sprite/child that represents the button
    public float pressScaleY = 0.6f;      // How much it squashes
    public float pressDuration = 0.2f;
    public float holdTime = 0.5f;


    public Color pressColor = Color.gray; // Flash color when pressed
    private Color originalColor;
    private SpriteRenderer sr;



    private int pressedCount = 0;
    private void Awake()
    {

        if (buttonVisual == null) buttonVisual = transform;
        sr = buttonVisual.GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(fortag))
        {
            pressedCount++;
            if (pressedCount == 1) // first slime presses
            {
                onActive.Invoke();
                PlayFeedback();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(fortag))
        {
            pressedCount--;
            if (pressedCount <= 0) // no slimes left
            {
                pressedCount = 0;
                onInactive.Invoke();
                ReleaseFeedback();
            }
        }
    }
    void PlayFeedback()
    {
        buttonVisual.DOKill();
        buttonVisual.DOScaleY(pressScaleY, pressDuration).SetEase(Ease.OutQuad);
        if (sr != null)
            sr.DOColor(pressColor, pressDuration).SetEase(Ease.OutQuad);


    }

    void ReleaseFeedback()
    {

        buttonVisual.DOKill();
        buttonVisual.DOScaleY(1f, pressDuration).SetEase(Ease.OutQuad);
        if (sr != null)
            sr.DOColor(originalColor, pressDuration).SetEase(Ease.OutQuad);
    }

}

