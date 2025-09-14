using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UiLevel5 : MonoBehaviour
{
    public static UiLevel5 instamce;

    public TextMeshProUGUI pointP1;
    public TextMeshProUGUI pointP2;

    public TextMeshProUGUI winnerText;

    public TextMeshProUGUI globalTimer;

    public int maxTime = 30;

    float currentime;

    int scoreP1 = 0;
    int scoreP2 = 0;

    bool isGameOver;


    private void Awake()
    {
        instamce = this;
    }
    private void Start()
    {
        currentime = maxTime;

        winnerText.text = "";

    }

    private void Update()
    {
        if (isGameOver) return;

        currentime -= Time.deltaTime;
        globalTimer.text = Mathf.CeilToInt(currentime).ToString();




        if (currentime <= 0)
        {

            EndGame();
        }
    }



    public void AddPoint(int playerId)
    {
        if (isGameOver) return;

        if (playerId == 1)
        {
            scoreP1++;
        }
        else if (playerId == 2)
        {
            scoreP2++;
        }

        UpdateScoreUI();

        // check win condition
        if (scoreP1 >= 30)
        {
            DeclareWinner("Player 1");
        }
        else if (scoreP2 >= 30)
        {
            DeclareWinner("Player 2");
        }
    }
      private void UpdateScoreUI()
    {
        pointP1.text = scoreP1.ToString();
        pointP2.text = scoreP2.ToString();
    }

    private void DeclareWinner(string winner)
    {
        winnerText.text = winner + " Wins!";
        isGameOver = true;
    }

    private void EndGame()
    {
        if (scoreP1 > scoreP2)
        {
            DeclareWinner("Player 1");
        }
        else if (scoreP2 > scoreP1)
        {
            DeclareWinner("Player 2");
        }
        else
        {
            winnerText.text = "Draw!";
        }

        isGameOver = true;
    }

}
