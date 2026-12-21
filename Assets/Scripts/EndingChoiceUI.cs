using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 마지막 엔딩 연출 (씬에 따로 놓을 필요 없음, 실행 중에 화면을 스스로 만듦)
// 단서 12개를 모두 모은 뒤 T키 → InventoryUI가 EndingChoiceUI.Begin() 호출
//  1. 단서 12개가 이어진 삽화가 나타남 → 잠시 후(또는 아무 키/클릭)
//  2. 검은 화면이 서서히 덮임 → 검은 배경 + 인물 스탠딩 + 대화창으로 최종 추론 대사
//  3. 대사가 끝나면 파란 NOA 화면 + 받아들인다 / 거절한다 버튼이 잠깐 나옴
//  4. 고르면 다시 검은 배경에서 엔딩 대사 → 정해 둔 줄부터 엔딩 삽화가 배경으로 깔림
//     (받아들인다: "(그 이후 우리는 분리 작업 후..." / 거절한다: "(1년 뒤)")
//  5. 대사가 끝나면 THE END → 아무 키나 누르면 처음 화면(Title_Scene)으로
// 이 Canvas는 Sort Order 5라서 대화창(10)이 항상 그림 위에 나옴
public class EndingChoiceUI : MonoBehaviour
{
    public const int RequiredClues = 12;

    public static EndingChoiceUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }   // 엔딩 중이면 true (이동, 조사, ESC 막을 때 사용)

    [Header("그림 (Resources 폴더 기준 경로, 확장자 없이)")]
    [SerializeField] private string finalImagePath = "Endings/final_clues";    // 단서 12개를 모았을 때 나오는 삽화
    [SerializeField] private string frameImagePath = "Title/title_bg";         // 선택 화면의 파란 NOA 화면
    [SerializeField] private string acceptButtonPath = "Endings/btn_accept";
    [SerializeField] private string rejectButtonPath = "Endings/btn_reject";
    [SerializeField] private string acceptImagePath = "Endings/ending_accept"; // 받아들인다 → 엔딩 1 (어두운 그림)
    [SerializeField] private string rejectImagePath = "Endings/ending_reject"; // 거절한다 → 엔딩 2 (밝은 그림)

    // 대사는 InventoryUI(GameUI 프리팹 → InventoryCanvas)의 엔딩 칸에 넣은 파일을 받아서 씀
    // → 대사 파일이 어느 폴더에 있든 상관없음
    private DialogueData imageDialogue, finalDialogue, acceptDialogue, rejectDialogue;

    [Header("이 글자가 들어간 줄부터 엔딩 삽화를 배경으로")]
    [SerializeField] private string acceptBackgroundFrom = "그 이후 우리는 분리 작업";
    [SerializeField] private string rejectBackgroundFrom = "1년 뒤";

    [Header("시간")]
    [SerializeField] private float fadeDuration = 1.2f;
    [SerializeField] private float finalImageHold = 2.5f;   // 최종 그림을 보여 주는 시간

    [SerializeField] private string titleScene = "Title_Scene";

    private CanvasGroup finalLayer, blackLayer, choiceLayer, endingLayer, endLayer;
    private Image endingImage;
    private Button acceptButton, rejectButton;
    private TextMeshProUGUI pressKeyText;

    // ---------- 바깥에서 부르는 것 ----------

    // 서로 다른 단서를 12개 이상 모았는지
    public static bool HasAllClues()
    {
        var cm = ClueManager.Instance;
        if (cm == null) return false;
        return cm.Collected.Where(c => c != null).Distinct().Count() >= RequiredClues;
    }

    // 엔딩 시작
    // image  : 단서 삽화가 나올 때 같이 뜨는 대사 (없으면 삽화만 잠깐)
    // final  : 검은 화면에서 선택지 전에 나오는 대사 (없으면 바로 선택지)
    // accept / reject : 받아들인다 / 거절한다 엔딩 대사
    public static void Begin(DialogueData image = null, DialogueData final = null,
                             DialogueData accept = null, DialogueData reject = null)
    {
        if (IsOpen) return;
        if (Instance == null) new GameObject("EndingChoiceUI").AddComponent<EndingChoiceUI>();
        var ui = Instance;
        ui.imageDialogue = image;
        ui.finalDialogue = final;
        ui.acceptDialogue = accept;
        ui.rejectDialogue = reject;
        ui.StartCoroutine(ui.Run(image));
    }

    // 예전 방식(ClueBoard의 Opens Ending Choice)에서 불러도 같은 연출
    public void Show() => Begin();

    // ---------- 흐름 ----------

    private void Awake()
    {
        Instance = this;
        IsOpen = false;
        EnsureEventSystem();
        BuildUI();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        IsOpen = false;
    }

    private IEnumerator Run(DialogueData imageDialogue)
    {
        IsOpen = true;
        Time.timeScale = 1f;
        blackLayer.blocksRaycasts = true;   // 뒤쪽 UI 클릭 막기

        // 1. 단서 삽화 + 동시에 대화창
        bool hasDialogue = imageDialogue != null && imageDialogue.lines.Count > 0 && DialogueManager.Instance != null;
        bool talkDone = !hasDialogue;
        if (hasDialogue) DialogueManager.Instance.StartDialogue(imageDialogue, () => talkDone = true);

        yield return Fade(finalLayer, 0f, 1f, fadeDuration * 0.7f);
        yield return null;

        if (hasDialogue)
        {
            while (!talkDone) yield return null;   // 대사를 다 넘길 때까지 삽화 유지
        }
        else
        {
            for (float t = 0f; t < finalImageHold && !AnyKeyPressed(); t += Time.unscaledDeltaTime)
                yield return null;
        }

        // 2. 검은 화면 → (넣어 둔 경우) 검은 배경에서 선택지 전 대사
        yield return Fade(blackLayer, 0f, 1f, fadeDuration);
        finalLayer.alpha = 0f;
        yield return new WaitForSecondsRealtime(0.3f);
        var final = finalDialogue == imageDialogue ? null : finalDialogue;   // 같은 대사가 두 번 나오지 않게
        PlayDialogue(final, () => StartCoroutine(ShowChoice()));
    }

    // 3. 선택지
    private IEnumerator ShowChoice()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        yield return Fade(choiceLayer, 0f, 1f, fadeDuration * 0.6f);
        SetInteractive(choiceLayer, true);
    }

    private void Choose(bool accept)
    {
        SetInteractive(choiceLayer, false);
        if (accept) StartCoroutine(PlayEnding(acceptImagePath, acceptDialogue, acceptBackgroundFrom));
        else StartCoroutine(PlayEnding(rejectImagePath, rejectDialogue, rejectBackgroundFrom));
    }

    // 4. 엔딩 대사 (정해 둔 줄이 나오면 엔딩 삽화가 배경으로 깔림)
    private IEnumerator PlayEnding(string imagePath, DialogueData dialogue, string backgroundFrom)
    {
        yield return Fade(choiceLayer, 1f, 0f, fadeDuration * 0.5f);
        endingImage.sprite = LoadSprite(imagePath);

        var dm = DialogueManager.Instance;
        bool shown = false;
        System.Action<DialogueLine> onLine = line =>
        {
            if (shown || line == null || string.IsNullOrEmpty(line.text)) return;
            if (!line.text.Contains(backgroundFrom)) return;
            shown = true;
            StartCoroutine(Fade(endingLayer, 0f, 1f, fadeDuration));
        };
        if (dm != null) dm.OnLineShown += onLine;

        if (dialogue == null)
        {
            Debug.LogWarning("[EndingChoiceUI] 엔딩 대사가 비어 있습니다. GameUI → InventoryCanvas의 엔딩 칸을 확인하세요.");
            StartCoroutine(Fade(endingLayer, 0f, 1f, fadeDuration));   // 대사가 없으면 그림이라도 보여 줌
        }

        PlayDialogue(dialogue, () =>
        {
            if (dm != null) dm.OnLineShown -= onLine;
            StartCoroutine(EndRoutine());
        });
    }

    private void PlayDialogue(DialogueData data, System.Action finished)
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(data, finished);
        else
            finished?.Invoke();
    }

    private IEnumerator EndRoutine()
    {
        // 5. 그림이 사라지고 THE END
        yield return new WaitForSecondsRealtime(0.5f);
        if (endingLayer.alpha > 0f) yield return Fade(endingLayer, endingLayer.alpha, 0f, fadeDuration);
        pressKeyText.alpha = 0f;
        yield return Fade(endLayer, 0f, 1f, fadeDuration);

        yield return new WaitForSecondsRealtime(1.5f);
        pressKeyText.alpha = 1f;
        while (!AnyKeyPressed()) yield return null;

        ReturnToTitle();
    }

    private void ReturnToTitle()
    {
        Time.timeScale = 1f;

        // 처음부터 다시 할 수 있도록 단서와 이벤트 기록을 지움
        if (ClueManager.Instance != null) Destroy(ClueManager.Instance.gameObject);
        if (StoryEventManager.Instance != null) Destroy(StoryEventManager.Instance.gameObject);

        if (Application.CanStreamedLevelBeLoaded(titleScene))
            SceneManager.LoadScene(titleScene);
        else
            Debug.LogWarning($"[EndingChoiceUI] {titleScene}이 Build Profiles의 Scene List에 없습니다.");
    }

    // ---------- 화면 만들기 ----------

    private void BuildUI()
    {
        var canvasGo = new GameObject("EndingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;   // 대화창(10)보다 아래

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var root = canvasGo.transform;

        // 그리는 순서: 최종 그림 → 검은 화면 → 선택 화면 → 엔딩 그림 → THE END
        finalLayer = CreateLayer("FinalImage", root);
        var finalImg = CreateImage("Image", finalLayer.transform, LoadSprite(finalImagePath));
        Stretch(finalImg.rectTransform, 0f);
        finalImg.preserveAspect = true;

        blackLayer = CreateLayer("Black", root);
        var black = blackLayer.gameObject.AddComponent<Image>();
        black.color = Color.black;

        // 선택 화면: 검은 바탕 위에 파란 NOA 화면(화면의 90%)
        choiceLayer = CreateLayer("Choice", root);
        var frameArea = new GameObject("FrameArea", typeof(RectTransform)).GetComponent<RectTransform>();
        frameArea.SetParent(choiceLayer.transform, false);
        Stretch(frameArea, 0.05f);

        var frameSprite = LoadSprite(frameImagePath);
        var frame = CreateImage("Frame", frameArea, frameSprite);
        Stretch(frame.rectTransform, 0f);
        var fitter = frame.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio = frameSprite != null ? frameSprite.rect.width / frameSprite.rect.height : 16f / 9f;

        // 버튼은 파란 화면 왼쪽 패널, NOA 로고 아래
        acceptButton = CreateButton("AcceptButton", frame.transform, LoadSprite(acceptButtonPath), 0.50f);
        rejectButton = CreateButton("RejectButton", frame.transform, LoadSprite(rejectButtonPath), 0.37f);
        acceptButton.onClick.AddListener(() => Choose(true));
        rejectButton.onClick.AddListener(() => Choose(false));

        endingLayer = CreateLayer("EndingImage", root);
        endingImage = CreateImage("Image", endingLayer.transform, null);
        Stretch(endingImage.rectTransform, 0f);
        endingImage.preserveAspect = true;

        endLayer = CreateLayer("TheEnd", root);
        var theEnd = CreateText("Title", endLayer.transform, "THE END", 96, new Vector2(0.5f, 0.55f));
        theEnd.characterSpacing = 12f;
        pressKeyText = CreateText("PressKey", endLayer.transform, "아무 키나 누르면 처음 화면으로 돌아갑니다", 30, new Vector2(0.5f, 0.38f));
        pressKeyText.color = new Color(0.65f, 0.85f, 1f, 1f);

        SetInteractive(choiceLayer, false);
    }

    private static CanvasGroup CreateLayer(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
        go.transform.SetParent(parent, false);
        Stretch((RectTransform)go.transform, 0f);
        var group = go.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
        return group;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    private static Button CreateButton(string name, Transform parent, Sprite sprite, float y)
    {
        var img = CreateImage(name, parent, sprite);
        img.raycastTarget = true;

        // 가로는 파란 화면 폭의 23%, 세로는 그림 비율에 맞춤
        var rt = img.rectTransform;
        rt.anchorMin = new Vector2(0.15f - 0.115f, y);
        rt.anchorMax = new Vector2(0.15f + 0.115f, y);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var fitter = img.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
        fitter.aspectRatio = sprite != null ? sprite.rect.width / sprite.rect.height : 4.3f;

        var button = img.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = new Color(0.85f, 0.85f, 0.85f, 1f);   // 평소엔 살짝 어둡게
        colors.highlightedColor = Color.white;                     // 마우스를 올리면 밝게
        colors.pressedColor = new Color(0.6f, 0.9f, 1f, 1f);
        colors.selectedColor = Color.white;
        button.colors = colors;
        return button;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Vector2 anchor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = new Vector2(1600f, size * 1.6f);

        var tmp = go.GetComponent<TextMeshProUGUI>();
        var font = Resources.Load<TMP_FontAsset>("Fonts/Pretendard-Regular SDF");
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void Stretch(RectTransform rt, float margin)
    {
        rt.anchorMin = new Vector2(margin, margin);
        rt.anchorMax = new Vector2(1f - margin, 1f - margin);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // 그림을 통째로 한 장의 스프라이트로 불러옴
    // (Sprite Mode가 Multiple로 잘게 잘려 있어도 상관없음)
    private static Sprite LoadSprite(string path)
    {
        var tex = Resources.Load<Texture2D>(path);
        if (tex == null)
        {
            Debug.LogWarning($"[EndingChoiceUI] Resources/{path} 그림을 찾지 못했습니다.");
            return null;
        }
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private static void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    // ---------- 도움 함수 ----------

    private static bool AnyKeyPressed()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        return (kb != null && kb.anyKey.wasPressedThisFrame)
            || (mouse != null && mouse.leftButton.wasPressedThisFrame);
    }

    private static void SetInteractive(CanvasGroup group, bool on)
    {
        group.interactable = on;
        group.blocksRaycasts = on;
    }

    private static IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }
}
