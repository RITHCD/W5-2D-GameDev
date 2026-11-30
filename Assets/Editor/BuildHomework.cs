using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class BuildHomework
{
    [MenuItem("Tools/Build Homework")]
    static void Build()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        BuildMenuScene();
        FixGameScene();
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
        };
        Debug.Log("Homework done. Open MenuScene and press Play.");
    }

    static Font GetFont()
    {
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static void SetupCanvas(GameObject canvas)
    {
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = canvas.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
    }

    static Text MakeText(Transform parent, string name, string content, int size, Color color, Vector2 pos, Vector2 boxSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = boxSize;
        Text t = go.GetComponent<Text>();
        t.font = GetFont();
        t.text = content;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        return t;
    }

    static Button MakeButton(Transform parent, string name, string label, Vector2 pos, Vector2 boxSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = boxSize;
        go.GetComponent<Image>().color = new Color(0.18f, 0.8f, 0.44f, 1f);

        Text t = MakeText(go.transform, "Text", label, 50, Color.white, Vector2.zero, Vector2.zero);
        RectTransform trt = t.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        return go.GetComponent<Button>();
    }

    static void BuildMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.2f, 0.29f, 0.37f, 1f);

        GameObject canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        SetupCanvas(canvas);
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        MakeText(canvas.transform, "TxtTitle", "Rock Paper Scissors", 100,
                 Color.white, new Vector2(0, 250), new Vector2(1400, 150));
        Button play = MakeButton(canvas.transform, "PlayButton", "Play", new Vector2(0, 0), new Vector2(400, 120));
        Button quit = MakeButton(canvas.transform, "QuitButton", "Quit", new Vector2(0, -170), new Vector2(400, 120));

        GameObject manager = new GameObject("MenuManager");
        MenuController mc = manager.AddComponent<MenuController>();
        UnityEventTools.AddVoidPersistentListener(play.onClick, new UnityAction(mc.OnPlayClick));
        UnityEventTools.AddVoidPersistentListener(quit.onClick, new UnityAction(mc.OnQuitClick));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MenuScene.unity");
    }

    static void FixGameScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity", OpenSceneMode.Single);

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null) SetupCanvas(canvas);

        GameObject gm = GameObject.Find("GameManager");
        GameManagerGuide old = gm.GetComponent<GameManagerGuide>();
        if (old != null) Object.DestroyImmediate(old);
        GameController gc = gm.GetComponent<GameController>();
        if (gc == null) gc = gm.AddComponent<GameController>();

        string[] names = { "1_Rock Button", "2_Paper Button", "3_Scissor Button" };
        foreach (string n in names)
        {
            GameObject b = GameObject.Find(n);
            if (b == null) continue;
            Button btn = b.GetComponent<Button>();
            for (int i = btn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(btn.onClick, i);
            UnityEventTools.AddObjectPersistentListener<GameObject>(
                btn.onClick, new UnityAction<GameObject>(gc.OnButtonClick), b);
        }

        Transform panel = GameObject.Find("Main Panel").transform;

        if (GameObject.Find("BackButton") == null)
        {
            Button back = MakeButton(panel, "BackButton", "Menu", new Vector2(-780, 450), new Vector2(250, 90));
            UnityEventTools.AddVoidPersistentListener(back.onClick, new UnityAction(gc.OnBackClick));
        }
        if (GameObject.Find("ResetButton") == null)
        {
            Button reset = MakeButton(panel, "ResetButton", "Reset", new Vector2(780, 450), new Vector2(250, 90));
            UnityEventTools.AddVoidPersistentListener(reset.onClick, new UnityAction(gc.OnResetClick));
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("Tools/Build Game Over")]
    static void BuildGameOver()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.2f, 0.29f, 0.37f, 1f);

        GameObject canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        SetupCanvas(canvas);
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        MakeText(canvas.transform, "TxtTitle", "Game Over", 110,
                 Color.white, new Vector2(0, 300), new Vector2(1400, 150));
        Text result = MakeText(canvas.transform, "TxtResult", "", 80,
                 new Color(0.95f, 0.77f, 0.06f, 1f), new Vector2(0, 150), new Vector2(1400, 120));
        Text score = MakeText(canvas.transform, "TxtScore", "", 60,
                 Color.white, new Vector2(0, 40), new Vector2(1400, 100));
        Button again = MakeButton(canvas.transform, "PlayAgainButton", "Play Again", new Vector2(0, -120), new Vector2(500, 120));
        Button menu = MakeButton(canvas.transform, "MenuButton", "Menu", new Vector2(0, -280), new Vector2(500, 120));

        GameObject manager = new GameObject("GameOverManager");
        GameOverController gc = manager.AddComponent<GameOverController>();
        gc.txtResult = result;
        gc.txtScore = score;
        UnityEventTools.AddVoidPersistentListener(again.onClick, new UnityAction(gc.OnPlayAgainClick));
        UnityEventTools.AddVoidPersistentListener(menu.onClick, new UnityAction(gc.OnMenuClick));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameOverScene.unity");

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameOverScene.unity", true)
        };
        Debug.Log("Game Over scene done.");
    }
}