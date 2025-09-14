using UnityEngine;

public class Level4Doors : MonoBehaviour
{

    public string forTag = "purple";

    public Collider2D colider;
    public Collider2D sensor;

    bool keyP;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(forTag))
        {
            keyP = true;
            UnlockDoorForAll();
            Physics2D.IgnoreCollision(collision, colider, true);
        }
    }

  
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(forTag))
        {
            LockDoorForAll();
           Physics2D.IgnoreCollision(collision, colider, false);
        }
    }

    private void UnlockDoorForAll()
    {
        // Disable the solid collider so *anyone* can pass
        colider.enabled = false;
    }

    private void LockDoorForAll()
    {
        // Re-enable solid collider so it blocks again
        colider.enabled = true;
    }


}
