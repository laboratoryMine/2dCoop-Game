using UnityEngine;
using UnityEngine.U2D;

public class ColorDoors : MonoBehaviour
{
    public GameObject blockingCollider;  


    public void OpenDoor()
    {
        if (blockingCollider != null)
            blockingCollider.gameObject.SetActive(false);

     

        Debug.Log($"{gameObject.name} opened!");
    }

    public void CloseDoor()
    {
        if (blockingCollider != null)
            blockingCollider.gameObject.SetActive(true);

  

        Debug.Log($"{gameObject.name} closed!");
    }
}

