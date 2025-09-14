using UnityEngine;

public class DoorController : MonoBehaviour
{
    public GameObject door;

    public wiaghtedButtons[] pressButtons;

    bool doorOpen;

    private void Update()
    {
        bool allPressed = true;

        foreach (var button in pressButtons) {

            if (!button.IsPressed) { 
            
            
            allPressed = false;
                break;
            
            }
        
        }
        if (allPressed != doorOpen)
        {
            door.SetActive(allPressed);
            doorOpen = allPressed;
        }
    }





}
