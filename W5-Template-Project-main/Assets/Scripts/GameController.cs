using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// Rock Paper Scissors
// 1 = Rock, 2 = Paper, 3 = Scissors, 4 = Unknown ("?")
//
// Supports both:
//  - Buttons calling OnButtonClick(GameObject) with the button itself.
//  - Dedicated PlayRock, PlayPaper and PlayScissors button events.
//  - The button is recognised by its name: it can contain "Rock", "Paper" or
//    "Scissors" (any case), or start with 1, 2 or 3 (e.g. "1_Rock").
//  - Texts can be legacy Text or TextMeshPro, either works.
public class GameController : MonoBehaviour
{
    public const int ScoreTarget = 5;
    public static string LastWinner { get; private set; }

    Image imgYou;
    Image imgCom;

    GameObject txtYou;
    GameObject txtCom;
    GameObject txtResult;

    int cntYou = 0;
    int cntCom = 0;

    void Start()
    {
        LastWinner = string.Empty;
        InitGame();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    void InitGame()
    {
        imgYou    = FindObject("ImgYou", "imgYOU")?.GetComponent<Image>();
        imgCom    = FindObject("ImgCom", "imgCam")?.GetComponent<Image>();
        txtYou    = FindObject("TxtYou", "txt You");
        txtCom    = FindObject("TxtCom", "txt Cam");
        txtResult = FindObject("TxtResult_", "TxtResult", "txtResult");

        // Mirror the computer's hand once so it faces the player
        if (imgCom != null) imgCom.transform.localScale = new Vector3(-1, 1, 1);

        SetText(txtResult, "Select the button below");
        SetText(txtYou, "0");
        SetText(txtCom, "0");
    }

    public void OnButtonClick(GameObject buttonObject)
    {
        if (buttonObject == null)
        {
            Debug.LogError("Button event did not pass a button GameObject.");
            return;
        }

        Debug.Log(buttonObject.name + " clicked");

        int you = GetChoice(buttonObject.name);
        if (you == 0)
        {
            Debug.LogError("Can't tell which hand '" + buttonObject.name +
                           "' is. Rename it to 1_Rock, 2_Paper or 3_Scissors.");
            return;
        }

        CheckResult(you);
    }

    public void PlayRock()
    {
        CheckResult(1);
    }

    public void PlayPaper()
    {
        CheckResult(2);
    }

    public void PlayScissors()
    {
        CheckResult(3);
    }

    // Reads the choice from the button name without crashing
    int GetChoice(string buttonName)
    {
        string n = buttonName.ToLower();

        if (n.Contains("rock"))     return 1;
        if (n.Contains("paper"))    return 2;
        if (n.Contains("scissor"))  return 3;

        if (n.Length > 0 && n[0] >= '1' && n[0] <= '3')
            return n[0] - '0';

        return 0;
    }

    void CheckResult(int yourResult)
    {
        int com = Random.Range(1, 4);   // 1..3 (upper bound is exclusive)
        int k = yourResult - com;

        if (k == 0)
        {
            SetText(txtResult, "Draw.");
        }
        else if (k == 1 || k == -2)
        {
            SetText(txtResult, "You win.");
            cntYou++;
        }
        else
        {
            SetText(txtResult, "Computer win.");
            cntCom++;
        }

        SetResult(yourResult, com);

        if (cntYou >= ScoreTarget || cntCom >= ScoreTarget)
        {
            LastWinner = cntYou >= ScoreTarget ? "You" : "Computer";
            SceneManager.LoadScene("EndScene");
        }
    }

    void SetResult(int you, int com)
    {
        SetSprite(imgYou, you);
        SetSprite(imgCom, com);

        SetText(txtYou, cntYou.ToString());
        SetText(txtCom, cntCom.ToString());
    }

    // ---------- helpers ----------

    void SetSprite(Image img, int id)
    {
        if (img == null) return;

        Sprite s = Resources.Load<Sprite>("img_" + id);
        if (s == null)
        {
            Debug.LogError("Sprite 'img_" + id + "' not found. Put it in Assets/Resources " +
                           "and set Texture Type to Sprite (2D and UI).");
            return;
        }
        img.sprite = s;
    }

    // Works for both legacy Text and TextMeshPro
    void SetText(GameObject go, string value)
    {
        if (go == null) return;

        Text t = go.GetComponent<Text>();
        if (t != null) { t.text = value; return; }

        TMP_Text tmp = go.GetComponent<TMP_Text>();
        if (tmp != null) { tmp.text = value; return; }

        Debug.LogError(go.name + " has no Text or TextMeshPro component.");
    }

    // Tries each name in order and reports a clear error if none exist
    GameObject FindObject(params string[] names)
    {
        foreach (string n in names)
        {
            GameObject go = GameObject.Find(n);
            if (go != null) return go;
        }

        Debug.LogError("Object not found in scene (must be active): " + string.Join(" / ", names));
        return null;
    }
}