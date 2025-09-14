using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class FanMove : MonoBehaviour
{
    public int playerIndex = 0;
    public bool isPlayerOne = true;   // P1 = true -> uses D, P2 = false -> uses RightArrow

 
    public float maxChargeTime = 1.5f;
    public float minSwingForce = 5f;
    public float maxSwingForce = 25f;
    public float swingArc = 45f;
    public float swingDuration = 0.15f;

    private float chargeTimer = 0f;
    private bool isCharging = false;
    private bool isSwinging = false;

    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        // pick key
        KeyCode key = isPlayerOne ? KeyCode.D : KeyCode.RightArrow;

        // hold -> charge
        if (Input.GetKeyDown(key))
        {
            isCharging = true;
            chargeTimer = 0f;
            Debug.Log($"{(isPlayerOne ? "P1" : "P2")} started charging!");
        }

        if (Input.GetKey(key) && isCharging)
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Min(chargeTimer, maxChargeTime);
        }

        // release -> swing
        if (Input.GetKeyUp(key) && isCharging)
        {
            ReleaseSwing();
        }
    }

    void ReleaseSwing()
    {
        isCharging = false;
        isSwinging = true;

        float chargePercent = chargeTimer / maxChargeTime;
        float swingForce = Mathf.Lerp(minSwingForce, maxSwingForce, chargePercent);

        Debug.Log($"{(isPlayerOne ? "P1" : "P2")} released swing with force {swingForce}");

        transform.DOKill();

        // forward + return swing
        transform
            .DOLocalRotateQuaternion(initialRotation * Quaternion.Euler(0, 0, swingArc), swingDuration / 2)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                transform
                    .DOLocalRotateQuaternion(initialRotation, swingDuration / 2)
                    .SetEase(Ease.InQuad)
                    .OnComplete(() => isSwinging = false);
            });

        chargeTimer = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isSwinging) return;
        if (!collision.gameObject.CompareTag("Box")) return;

        Rigidbody2D boxRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (boxRb == null) return;

        Vector2 hitDir = (collision.transform.position - transform.position).normalized;

        float chargePercent = Mathf.Clamp01(chargeTimer / maxChargeTime);
        float appliedForce = Mathf.Lerp(minSwingForce, maxSwingForce, chargePercent);

        boxRb.linearVelocity = Vector2.zero;
        boxRb.AddForce(hitDir * appliedForce, ForceMode2D.Impulse);
        boxRb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);

        Debug.Log($"{(isPlayerOne ? "P1" : "P2")} hit box with {appliedForce}");
    }
}


