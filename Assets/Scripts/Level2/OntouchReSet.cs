using UnityEngine;
using UnityEngine.SceneManagement;

public class OntouchReSet : MonoBehaviour
{
    ColorCodedDAta colortag;

    public string boxColorTag; 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject obj = collision.gameObject;
        InteractionControl player = obj.GetComponent<InteractionControl>();
        if (player != null)
        {

            if (!player.slimeData.colorName.Equals(boxColorTag))
            {
            
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
