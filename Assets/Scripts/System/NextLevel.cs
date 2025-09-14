using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public string nextLevel;


    private bool player1Ready = false;
    private bool player2Ready = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var interaction = collision.GetComponent<InteractionControl>();
        if (interaction != null)
        {
            if (interaction.slimeData.colorName == "white") player1Ready = true;
            if (interaction.slimeData.colorName == "purple") player2Ready = true;


            CheckBothPlayers();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        var interaction = other.GetComponent<InteractionControl>();

        if (interaction != null)
        {

            if (interaction.slimeData.colorName == "white") player1Ready = false;
            if (interaction.slimeData.colorName == "purple") player2Ready = false;

        }
    }

    void CheckBothPlayers()
    {
        if (player1Ready && player2Ready)
        {
            SceneManager.LoadScene(nextLevel);
        }
    }

}
