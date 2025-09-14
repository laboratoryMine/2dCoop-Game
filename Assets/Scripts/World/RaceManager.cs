using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{

    public Transform p1;
    public Transform p2;

    public Transform finishLine;

    public TextMeshProUGUI globalText;

    public TextMeshProUGUI timerP1Text;
    public TextMeshProUGUI timerP2Text;
    public TextMeshProUGUI winnerText;

    float timerP1 = 0f;
    float timerP2 = 0f;
    float globalTimer=0f;

    bool p1Finished;
    bool p2Finished;

    bool raseStarted;



    public string nextLevelName = "Level4";
    private void Start()
    {
        winnerText.text = "";
        timerP1Text.text = "00:00";
        timerP2Text.text = "00:00";
        globalText.text = "00:00";
        raseStarted = true;
    }
    private void Update()
    {
        if (!raseStarted) return;


        globalTimer += Time.deltaTime;
        globalText.text = FormatTime(globalTimer);

        if (!p1Finished) timerP1 += Time.deltaTime;
        if(!p2Finished) timerP2 += Time.deltaTime;

        timerP1Text.text = FormatTime(timerP1);
        timerP2Text.text= FormatTime(timerP2);

        if(!p1Finished && p1.position.y >= finishLine.position.y)
        {
            p1Finished = true;
            CheckWin();
        }

        if(!p2Finished && p2.position.y >= finishLine.position.y)
        {
            p2Finished = true;
            CheckWin();
        }

    }
    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconda = Mathf.FloorToInt(time % 60);
        return string.Format("{0:00}:{1:00}",minutes,seconda);
    }

    void CheckWin()
    {
        if (p1Finished && !p2Finished)
        {
            winnerText.text = "Player 1 Wins!";
        }
        else if (p2Finished && !p1Finished)
        {
            winnerText.text = "Player 2 Wins!";
        }
        else if (p1Finished && p2Finished)
        {
            // Both finished same frame, compare times
            if (timerP1 < timerP2) winnerText.text = "Player 1 Wins!";
            else if (timerP2 < timerP1) winnerText.text = "Player 2 Wins!";
            else winnerText.text = "Tie!";
        }

        raseStarted = false;
        Invoke(nameof(LoadNextLevel), 4f);
    }
    void LoadNextLevel()
    {
        SceneManager.LoadScene(nextLevelName);
    }
}
