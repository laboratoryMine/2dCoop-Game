using UnityEngine;
using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    public int maxLives = 3;

    int CurrentLives;

    public Image[] life;

    public Color full = Color.green;
    public Color empty = Color.red;

    public Sprite fullS;
    public Sprite emptyS;


    public ColorCodedDAta colorData;
    private void Awake()
    {
        CurrentLives = maxLives;
        UpdateUI();

    }

    void UpdateUI()
    {
        for (int i = 0; i < life.Length; i++)
        {

            if(i< CurrentLives)
            {
                life[i].sprite = fullS;
                life[i].color = full;

            }
            else {

                life[i].sprite = emptyS;
                life[i].color = empty;
            }
        }
    }

   public void GetDamaged(int amount)
    {
        CurrentLives-= amount;
        UpdateUI();

        if (CurrentLives <= 0)
        {

            Destroy(gameObject, 2f);
        }
        
        }

   
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject)
        {
            Debug.Log(collision.gameObject.tag);
        }
        if (collision.gameObject.CompareTag(colorData.interactableTag))
        {
            GetDamaged(1);
        }
    }
}
