using UnityEngine;



[CreateAssetMenu(fileName = "ColorData" , menuName ="ColorData")]
public class ColorCodedDAta : ScriptableObject
{
   public string colorName;
    public Color colorHue;
    public string interactableTag;
    public LayerMask doors;


}
