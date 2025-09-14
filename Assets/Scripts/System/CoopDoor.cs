using UnityEngine;

public class CoopDoor : MonoBehaviour
{

    public ColorDoors door;
    public ButtonColor p1button;
    public ButtonColor p2button;

    public float syncZTimer = 1f;

    float p1LastPress = -10f;
    float p2LastPress = -10f;
    bool doorOpend = false;

    private void Start()
    {
        p1button.onActive.AddListener(OnP1Pressed);
        p2button.onActive.AddListener(OnP2Pressed);

    }

    private void OnP1Pressed()
    {
        p1LastPress = Time.time;
        CheckSync();
    }

    private void OnP2Pressed()
    {
        p2LastPress = Time.time;
        CheckSync();
    }


    private void CheckSync()
    {
        // If presses are close enough in time, open the door
        if (Mathf.Abs(p1LastPress - p2LastPress) <= syncZTimer && !doorOpend)
        {
            doorOpend = true;
            door.OpenDoor();
        }
    }

}
