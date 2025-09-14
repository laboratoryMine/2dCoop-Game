using UnityEngine;

public class LevelManager : MonoBehaviour
{
  public static LevelManager Instance;
    //ui
    
    private void Awake()
    {
        Instance = this;
    }



}
