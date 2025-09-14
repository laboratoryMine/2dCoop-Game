using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : NetworkBehaviour
{



    public int playerIndex = 0;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

  

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool jumpPressed;

    SpriteRenderer sprite;

    Animator anim;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (!IsOwner) return;

       

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
      

            if(moveInput.x < 0)
            {
                sprite.flipX = true;
            }
            else
            {
                sprite.flipX = false;
        }
        if (rb.linearVelocity.magnitude > 0.1f)
        {
                anim.SetBool("Run", true);
            }
        else
        {
            anim.SetBool("Run", false);

        }


        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.linearVelocity += Vector2.up * jumpForce;
            jumpPressed = false;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

    }

    public void OnJump(InputAction.CallbackContext context)
    {

        anim.SetTrigger("Jump");
        if (context.started && isGrounded)
            jumpPressed = true;

    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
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
}
