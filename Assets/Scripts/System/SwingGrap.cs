using UnityEngine;

public class SwingGrap : MonoBehaviour
{
    public bool isPlayerOne = true; // true = WASD, false = arrows

    public float minForce = 5f;
    public float maxForce = 25f;

    private float chargeTime = 1.5f;
    private bool isCharging = false;

    float currentCharge = 0f;
    private Rigidbody2D rb;

    [Header("Visuals")]
     LineRenderer aimLine;
    public float lineLengthMultiplier = 2f;


    Animator anim;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        aimLine = GetComponent<LineRenderer>();
        if (aimLine != null)
        {
            aimLine.positionCount = 2;
            aimLine.enabled = false;
        }
    }

    void Update()
    {

        Vector3 pos = transform.position;
        pos.z = 0;
        transform.position = pos;
        // Direction input
        float horizontal = isPlayerOne ? Input.GetAxisRaw("Horizontal") : Input.GetAxisRaw("Horizontal2");
        float vertical = isPlayerOne ? Input.GetAxisRaw("Vertical") : Input.GetAxisRaw("Vertical2");
        Vector2 direction = new Vector2(horizontal, vertical).normalized;
        if (direction.magnitude == 0) direction = Vector2.up;


        KeyCode goKey = isPlayerOne ? KeyCode.E : KeyCode.Slash; // P2 = ? key
                                                                 // Update aim line

        aimLine.enabled = true;

        if (Input.GetKey(goKey))
        {
            if (aimLine != null) aimLine.enabled = true;
            // Charge based on how long the button was held
            currentCharge += Time.deltaTime;
            currentCharge = Mathf.Min(currentCharge, chargeTime);

            // Launch on button release

            if (aimLine != null)
            {
                aimLine.enabled = true;
                aimLine.SetPosition(0, new Vector3(transform.position.x, transform.position.y, 0));
                aimLine.SetPosition(1, new Vector3(transform.position.x, transform.position.y, 0) + (Vector3)(direction * maxForce * lineLengthMultiplier / 2f));
            }



        }
        else
        {

            if (aimLine != null) aimLine.enabled = false;
        
         }
        if (Input.GetKeyUp(goKey))
        {
            float chargePercent = currentCharge / chargeTime;
            float force = Mathf.Lerp(minForce, maxForce, chargePercent);

            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * force, ForceMode2D.Impulse);

            currentCharge = 0f;
            if (aimLine != null) aimLine.enabled = false;
        }
   
      
    }
}


