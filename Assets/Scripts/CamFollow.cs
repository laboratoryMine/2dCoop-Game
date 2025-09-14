using UnityEngine;

public class CamFollow : MonoBehaviour
{

    public Transform playerPos;
    public float smoothSpeed = 5f;
    Vector2 pos;
    public Vector2 offset;            // x,y offset from player

    private float fixedZ;

    private void Awake()
    {
        fixedZ = transform.position.z;
    }
    private void LateUpdate()
    {


        Vector3 targetPos = new Vector3(playerPos.position.x + offset.x,
                                   playerPos.position.y + offset.y,
                                   fixedZ);


        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);

    }
}
