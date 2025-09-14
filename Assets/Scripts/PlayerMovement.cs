using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    public float jumpHeight = 9f;
    public float run = 15f;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isJump;

    public LayerMask groundLayer;
    public Transform groundCheck;

    int maxJumps = 1;
    int currentJumpCount = 0;
    Animator anim;
    float currentSpeed;

    public Vector3 move;
    public bool jump;
    public bool running;

    public void Movement(InputAction.CallbackContext ctx)
    {
         move = ctx.ReadValue<Vector2>();
        
    }
    public void Jump(InputAction.CallbackContext ctx) {
        jump = ctx.action.triggered;

    }

    public void Run(InputAction.CallbackContext ctx)
    {
        running = ctx.action.triggered;
    }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

       // currentSpeed = speed;
    }

    private void Update()
    {

        Vector3 player = new Vector3(move.x, -0.5f , move.y);
      //  rb.linearVelocity = player * speed;

        if (running)
        {
            currentSpeed = run;
            rb.linearVelocity = player * currentSpeed;
        }
        else
        {
            currentSpeed = speed;
            rb.linearVelocity = player * currentSpeed;
        }

       
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            isGrounded = true;

        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = false;

        }
    }
    private void FixedUpdate()
    {
        if (jump && isGrounded )
        {

            rb.AddForce(Vector2.up * jumpHeight,ForceMode2D.Impulse);
        }
   
    }

    
    /*

    private void Update()
    {
        float leftRight = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(leftRight * speed, rb.linearVelocity.y);
        if(rb.linearVelocity.magnitude > 0.1)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);

        }
        if (leftRight < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1); // Facing left
        }
        else if (leftRight > 0)
        {
            transform.localScale = new Vector3(1, 1, 1); // Facing right
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            anim.SetTrigger("Hit");
        }

        // Check ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        if (isGrounded) {
            currentJumpCount =  0;
        }
        // Jump pressed
        if (Input.GetKeyDown(KeyCode.Space) && currentJumpCount < maxJumps)
        {
            isJump = true;
            currentJumpCount++;
            if (currentJumpCount ==0)
            {


                anim.SetTrigger("Jump");
            }if (currentJumpCount == 1) {

                anim.SetTrigger("Jump2");
            }
        }
    }

    private void FixedUpdate()
    {
        if (isJump)
        {
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
            isJump = false;
        }
    }
    */
}
