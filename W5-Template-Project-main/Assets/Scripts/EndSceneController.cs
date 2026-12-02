using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndSceneController : MonoBehaviour
{
    void Start()
    {
        Text winnerText = GameObject.Find("TxtWinner")?.GetComponent<Text>();
        if (winnerText == null)
        {
            Debug.LogError("EndScene is missing a Text object named TxtWinner.");
            return;
        }

        string winner = GameController.LastWinner;
        if (string.IsNullOrEmpty(winner))
        {
            Debug.LogError("No game winner was recorded before loading EndScene.");
            winnerText.text = "Game over";
            return;
        }

        winnerText.text = winner + " wins!";
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("ww");
    }

    public void ReturnToStart()
    {
        SceneManager.LoadScene("StartScene");
    }
}
