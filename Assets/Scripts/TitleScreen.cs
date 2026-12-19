using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 첫 화면(타이틀). 빈 씬에 빈 오브젝트 하나 만들고 이 스크립트만 붙이면
// 배경, START / QUIT 버튼, EventSystem까지 실행할 때 자동으로 만들어짐
// 그림: Resources/Title/title_bg, title_start, title_quit
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private string firstScene = "Spawn_Scene";   // START를 누르면 갈 씬

    [Header("버튼 위치 (화면 비율 0~1)")]
    [SerializeField] private Vector2 startButtonPos = new Vector2(0.15f, 0.50f);
    [SerializeField] private Vector2 quitButtonPos = new Vector2(0.15f, 0.37f);
    [SerializeField] private float buttonWidth = 420f;                // 1920x1080 기준 버튼 가로 크기

    [SerializeField] private float fadeInDuration = 0.8f;

    private CanvasGroup group;
    private Button startButton;
    private Button quitButton;

    private void Awake()
    {
        Time.timeScale = 1f;
        EnsureCamera();
        EnsureEventSystem();
        BuildUI();
    }

    private IEnumerator Start()
    {
        // 첫 화면이 서서히 나타남
        for (float t = 0f; t < fadeInDuration; t += Time.unscaledDeltaTime)
        {
            group.alpha = t / fadeInDuration;
            yield return null;
        }
        group.alpha = 1f;
        group.interactable = true;
    }

    private void OnStartClicked()
    {
        startButton.interactable = false;
        quitButton.interactable = false;

        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadScene(firstScene, "");   // 검은 화면으로 서서히 넘어감
        else
            SceneManager.LoadScene(firstScene);
    }

    private void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;           // 에디터에서는 플레이 종료
#else
        Application.Quit();                                         // 빌드한 게임에서는 프로그램 종료
#endif
    }

    // ---------- 화면 만들기 ----------

    private void BuildUI()
    {
        var canvasGo = new GameObject("TitleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        group = canvasGo.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;

        // 배경 (화면 전체)
        var bg = CreateImage("Background", canvasGo.transform, LoadSprite("Title/title_bg"));
        var bgRt = bg.rectTransform;
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        bg.raycastTarget = false;

        startButton = CreateButton("StartButton", canvasGo.transform, LoadSprite("Title/title_start"), startButtonPos);
        quitButton = CreateButton("QuitButton", canvasGo.transform, LoadSprite("Title/title_quit"), quitButtonPos);

        startButton.onClick.AddListener(OnStartClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
    }

    private Button CreateButton(string name, Transform parent, Sprite sprite, Vector2 anchor)
    {
        var img = CreateImage(name, parent, sprite);
        img.preserveAspect = true;

        var rt = img.rectTransform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        float aspect = sprite != null ? sprite.rect.height / sprite.rect.width : 0.2f;
        rt.sizeDelta = new Vector2(buttonWidth, buttonWidth * aspect);

        var button = img.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = new Color(0.85f, 0.85f, 0.85f, 1f);     // 평소엔 살짝 어둡게
        colors.highlightedColor = Color.white;                       // 마우스를 올리면 밝게
        colors.pressedColor = new Color(0.6f, 0.9f, 1f, 1f);
        colors.selectedColor = Color.white;
        button.colors = colors;
        return button;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        if (sprite == null) Debug.LogWarning($"[TitleScreen] Resources/Title 에서 {name} 그림을 찾지 못했습니다.");
        return img;
    }

    // 그림을 통째로 한 장의 스프라이트로 불러옴 (Sprite Mode가 Multiple이어도 상관없음)
    private static Sprite LoadSprite(string path)
    {
        var tex = Resources.Load<Texture2D>(path);
        if (tex == null) return null;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private static void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    private static void EnsureCamera()
    {
        if (Camera.main != null) return;
        var camGo = new GameObject("Main Camera", typeof(Camera));
        camGo.tag = "MainCamera";
        var cam = camGo.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
    }
}
