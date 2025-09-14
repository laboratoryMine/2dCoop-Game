using UnityEngine;

public class TwoPlayerCameraFollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    [Header("Camera Settings")]
    public float verticalOffset = 2f;       // Offset above the midpoint
    public float horizontalSmoothTime = 0.2f; // Smoothing for X movement
    public float verticalSmoothTime = 0.2f;   // Smoothing for Y movement
    public bool clampX = true;              // Optional clamp so camera doesn't go off bounds
    public float minX = -10f;
    public float maxX = 10f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (player1 == null || player2 == null) return;

        // Midpoint between players
        Vector3 midpoint = (player1.position + player2.position) / 2f;

        // Desired camera position
        Vector3 targetPos = new Vector3(midpoint.x, midpoint.y + verticalOffset, transform.position.z);

        // Optional horizontal clamp
        if (clampX)
            targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);

        // Smoothly move camera
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, horizontalSmoothTime);
    }
}
