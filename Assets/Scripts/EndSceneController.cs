using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndSceneController : MonoBehaviour
{
    [SerializeField] private Text winnerText;

    void Start()
    {
        if (winnerText == null)
        {
            Debug.LogError("Assign the winner Text in the Inspector.");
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
        GameController.LastWinner = null;
        SceneManager.LoadScene("ww");
    }

    public void ReturnToStart()
    {
        SceneManager.LoadScene("StartScene");
    }
}