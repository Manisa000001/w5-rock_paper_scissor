using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class RpsSceneBuilder
{
    const string SceneFolder = "Assets/Scenes";

    [InitializeOnLoadMethod]
    static void BuildScenesIfMissing()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            bool missingStart = AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFolder + "/StartScene.unity") == null;
            bool missingEnd = AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFolder + "/EndScene.unity") == null;
            if (missingStart || missingEnd)
            {
                BuildAll();
            }
        };
    }

    [MenuItem("Tools/Rock Paper Scissors/Build Game Scenes")]
    public static void BuildAll()
    {
        BuildStartScene();
        BuildGameScene();
        BuildEndScene();

        AssetDatabase.Refresh();
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SceneFolder + "/StartScene.unity", true),
            new EditorBuildSettingsScene("Assets/ww.unity", true),
            new EditorBuildSettingsScene(SceneFolder + "/EndScene.unity", true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(SceneFolder + "/StartScene.unity", OpenSceneMode.Single);
        Debug.Log("Built StartScene, ww gameplay scene and EndScene.");
    }

    static void BuildStartScene()
    {
        Canvas canvas = CreateScene("StartScene");
        CreateBackground(canvas.transform);
        CreateText(canvas.transform, "Title", "ROCK  PAPER  SCISSORS", 72, new Vector2(0, 210), new Vector2(1200, 110));
        CreateText(canvas.transform, "Subtitle", "First player to " + GameController.ScoreTarget + " wins", 36, new Vector2(0, 90), new Vector2(800, 70));

        SceneFlowController flow = new GameObject("SceneFlowController").AddComponent<SceneFlowController>();
        Button startButton = CreateButton(canvas.transform, "StartButton", "PLAY", new Vector2(0, -100), new Vector2(360, 110), new Color(0.18f, 0.62f, 0.53f));
        UnityEventTools.AddPersistentListener(startButton.onClick, flow.StartGame);
        SaveCurrentScene("StartScene");
    }

    static void BuildGameScene()
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/ww.unity", OpenSceneMode.Single);
        RenameObject("imgYOU", "ImgYou");
        RenameObject("imgCam", "ImgCom");
        RenameObject("txt You", "TxtYou");
        RenameObject("txt Cam", "TxtCom");
        RenameObject("txtResult", "TxtResult_");

        GameObject managerObject = GameObject.Find("Game Manager");
        if (managerObject == null)
        {
            throw new System.InvalidOperationException("The ww scene is missing its Game Manager object.");
        }

        GameManager placeholder = managerObject.GetComponent<GameManager>();
        if (placeholder != null)
        {
            Object.DestroyImmediate(placeholder);
        }
        GameController game = managerObject.GetComponent<GameController>();
        if (game == null)
        {
            game = managerObject.AddComponent<GameController>();
        }

        ConfigureChoiceButton("rock_button", "1_Rock Button", game.PlayRock);
        ConfigureChoiceButton("paper_button", "2_Paper Button", game.PlayPaper);
        ConfigureChoiceButton("scissor_button", "3_Scissors Button", game.PlayScissors);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildEndScene()
    {
        Canvas canvas = CreateScene("EndScene");
        CreateBackground(canvas.transform);
        CreateText(canvas.transform, "Title", "GAME OVER", 68, new Vector2(0, 245), new Vector2(1000, 100));
        CreateText(canvas.transform, "TxtWinner", "Winner", 54, new Vector2(0, 100), new Vector2(1000, 90));

        EndSceneController endController = new GameObject("EndSceneController").AddComponent<EndSceneController>();
        Button playAgain = CreateButton(canvas.transform, "PlayAgainButton", "PLAY AGAIN", new Vector2(0, -70), new Vector2(400, 95), new Color(0.18f, 0.62f, 0.53f));
        Button menu = CreateButton(canvas.transform, "MainMenuButton", "MAIN MENU", new Vector2(0, -195), new Vector2(400, 95), new Color(0.25f, 0.38f, 0.58f));
        UnityEventTools.AddPersistentListener(playAgain.onClick, endController.PlayAgain);
        UnityEventTools.AddPersistentListener(menu.onClick, endController.ReturnToStart);
        SaveCurrentScene("EndScene");
    }

    static Canvas CreateScene(string name)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Scene scene = SceneManager.GetActiveScene();
        scene.name = name;

        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.backgroundColor = new Color(0.055f, 0.09f, 0.16f);

        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        return canvas;
    }

    static void CreateBackground(Transform parent)
    {
        GameObject background = CreateRect(parent, "Background", Vector2.zero, new Vector2(1920, 1080));
        Image image = background.AddComponent<Image>();
        RectTransform rect = background.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        image.color = new Color(0.055f, 0.09f, 0.16f);
    }

    static void ConfigureChoiceButton(string oldName, string newName, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = GameObject.Find(oldName);
        if (buttonObject == null)
        {
            buttonObject = GameObject.Find(newName);
        }
        if (buttonObject == null)
        {
            throw new System.InvalidOperationException("The ww scene is missing button " + oldName + ".");
        }
        buttonObject.name = newName;

        Button button = buttonObject.GetComponent<Button>();
        if (button == null)
        {
            button = buttonObject.AddComponent<Button>();
        }
        Image image = buttonObject.GetComponent<Image>();
        if (image == null)
        {
            throw new System.InvalidOperationException(newName + " is missing its Image component.");
        }
        button.targetGraphic = image;

        GameController[] duplicateControllers = buttonObject.GetComponents<GameController>();
        foreach (GameController duplicate in duplicateControllers)
        {
            Object.DestroyImmediate(duplicate);
        }
        ButtonController buttonController = buttonObject.GetComponent<ButtonController>();
        if (buttonController != null)
        {
            Object.DestroyImmediate(buttonController);
        }

        while (button.onClick.GetPersistentEventCount() > 0)
        {
            UnityEventTools.RemovePersistentListener(button.onClick, 0);
        }
        button.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(button.onClick, onClick);
        EditorUtility.SetDirty(button);
    }

    static void RenameObject(string oldName, string newName)
    {
        GameObject gameObject = GameObject.Find(oldName);
        if (gameObject == null && GameObject.Find(newName) != null)
        {
            return;
        }
        if (gameObject == null)
        {
            throw new System.InvalidOperationException("The ww scene is missing object " + oldName + ".");
        }
        gameObject.name = newName;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 position, Vector2 size, Color color)
    {
        GameObject buttonObject = CreateRect(parent, name, position, size);
        Image image = buttonObject.AddComponent<Image>();
        image.color = color;
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;

        Text text = CreateText(buttonObject.transform, "Label", label, 36, Vector2.zero, size);
        text.fontStyle = FontStyle.Bold;
        text.raycastTarget = false;
        return button;
    }

    static Text CreateText(Transform parent, string name, string value, int fontSize, Vector2 position, Vector2 size)
    {
        GameObject textObject = CreateRect(parent, name, position, size);
        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        return text;
    }

    static GameObject CreateRect(Transform parent, string name, Vector2 position, Vector2 size)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return gameObject;
    }

    static void SaveCurrentScene(string name)
    {
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), SceneFolder + "/" + name + ".unity");
    }
}
