using UnityEngine;

public class Pendulum_Force : MonoBehaviour
{
    public int playerId = 1;

    public float TangentForce = 1.0f;
    public Rigidbody2D PivotBody;
    private Rigidbody2D BallBody;


    public KeyCode clockwiseKey = KeyCode.RightArrow;
    public KeyCode anticlockwiseKey = KeyCode.LeftArrow;
    void Start()
    {
        BallBody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var clockwise = Input.GetKeyDown(clockwiseKey);
        var anticlockwise = Input.GetKeyDown(anticlockwiseKey);

        var constraint = (PivotBody.position - BallBody.position).normalized;

        if (clockwise)
        {
            var force = new Vector2(-constraint.y, constraint.x) * TangentForce;
            BallBody.AddForce(force, ForceMode2D.Impulse);
        }

        if (anticlockwise)
        {
            var force = new Vector2(constraint.y, -constraint.x) * TangentForce;
            BallBody.AddForce(force, ForceMode2D.Impulse);
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fruit"))
        {
            UiLevel5.instamce.AddPoint(playerId);

            Destroy(collision.gameObject);
        }
    }
}
