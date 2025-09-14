using UnityEngine;

public class InteractionControl : MonoBehaviour
{

   public ColorCodedDAta slimeData;

    private void Start()
    {
       gameObject.tag = slimeData.colorName;
    }

    public bool CanInteract(GameObject t) {

        return t.CompareTag(slimeData.interactableTag);

    }

    public bool CanPassThrough(GameObject t) {

        return ((1 << t.layer) & slimeData.doors) != 0;


    }
}
