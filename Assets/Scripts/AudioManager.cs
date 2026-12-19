using UnityEngine;
using UnityEngine.InputSystem;

// 배경 음악 + 클릭 소리 (씬에 따로 놓을 필요 없음, 게임이 시작될 때 스스로 만들어짐)
//  - 대화 중 / 엔딩 중 : 메인 음악 스토리   (Resources/Audio/bgm_story)
//  - 단서판을 열고 있을 때 : 추리 음악      (Resources/Audio/bgm_deduce)
//  - 나머지 (이동, 처음 화면 등) : 기본 음악 (Resources/Audio/bgm_default)
//  - 마우스 왼쪽 클릭 : UI 클릭 소리        (Resources/Audio/sfx_click)
// 세 곡은 계속 같이 재생되고 볼륨만 서서히 바뀜 → 다시 돌아오면 이어서 들림
public class AudioManager : MonoBehaviour
{
    public enum Track { Default, Story, Deduce }

    public static AudioManager Instance { get; private set; }

    [Range(0f, 1f)] public float bgmVolume = 0.5f;
    [Range(0f, 1f)] public float clickVolume = 0.8f;
    public float fadeTime = 1.0f;        // 곡이 바뀔 때 서서히 넘어가는 시간
    public float switchDelay = 0.4f;     // 이 시간 동안 상황이 유지돼야 곡을 바꿈 (짧은 메시지에 곡이 튀지 않게)

    private AudioSource[] bgm;
    private AudioSource sfx;
    private AudioClip clickClip;

    private Track current = Track.Default;
    private Track pending = Track.Default;
    private float pendingTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (Instance != null) return;
        var go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        Instance = this;

        bgm = new AudioSource[3];
        bgm[(int)Track.Default] = CreateBgm("Audio/bgm_default");
        bgm[(int)Track.Story] = CreateBgm("Audio/bgm_story");
        bgm[(int)Track.Deduce] = CreateBgm("Audio/bgm_deduce");
        bgm[(int)Track.Default].volume = bgmVolume;   // 처음엔 기본 음악

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        clickClip = Resources.Load<AudioClip>("Audio/sfx_click");
    }

    private AudioSource CreateBgm(string path)
    {
        var src = gameObject.AddComponent<AudioSource>();
        src.clip = Resources.Load<AudioClip>(path);
        if (src.clip == null) Debug.LogWarning($"[AudioManager] Resources/{path} 음악을 찾지 못했습니다.");
        src.loop = true;
        src.playOnAwake = false;
        src.volume = 0f;
        src.ignoreListenerPause = true;
        if (src.clip != null) src.Play();
        return src;
    }

    private void Update()
    {
        // 클릭 소리
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) PlayClick();

        // 지금 상황에 맞는 곡 고르기 (잠깐 바뀐 건 무시)
        var target = DecideTrack();
        if (target != pending) { pending = target; pendingTime = 0f; }
        pendingTime += Time.unscaledDeltaTime;
        if (pending != current && pendingTime >= switchDelay) current = pending;

        // 볼륨을 서서히 바꿈
        float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeTime) * bgmVolume;
        for (int i = 0; i < bgm.Length; i++)
        {
            float goal = i == (int)current ? bgmVolume : 0f;
            bgm[i].volume = Mathf.MoveTowards(bgm[i].volume, goal, step);
        }
    }

    private static Track DecideTrack()
    {
        if (EndingChoiceUI.IsOpen) return Track.Story;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen) return Track.Story;
        if (InventoryUI.Instance != null && InventoryUI.Instance.IsClueBoardOpen) return Track.Deduce;
        return Track.Default;
    }

    public void PlayClick()
    {
        if (clickClip != null) sfx.PlayOneShot(clickClip, clickVolume);
    }
}
