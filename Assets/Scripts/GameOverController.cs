using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public Text txtResult;
    public Text txtScore;

    void Start()
    {
        txtResult.text = GameResult.message;
        txtScore.text = "You " + GameResult.you + " - " + GameResult.com + " Computer";
    }

    public void OnPlayAgainClick()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OnMenuClick()
    {
        SceneManager.LoadScene("MenuScene");
    }
}