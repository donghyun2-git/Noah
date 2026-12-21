using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 씬을 나갈 때 한 번만 일어나는 이야기 이벤트 (예: 첫 번째 방을 나가는 순간 연구원 대사 → 단서 획득)
[Serializable]
public class LeaveSceneEvent
{
    public string eventId = "leave_first_room"; // 이벤트 이름 (한 번만 재생되게 구분하는 용도, 서로 다르게)
    public string fromScene = "Spawn_Scene";     // 이 씬에서 나갈 때
    public string toScene;                       // 이 씬으로 갈 때만 (비우면 어디로 나가든)
    public DialogueData dialogue;                // 보여 줄 대사 (연구원 대사)
    public ClueData clue;                        // 대사가 끝난 뒤 얻을 단서 (Clue_4)
}

// 사용: Spawn_Scene에 빈 오브젝트(Hierarchy 맨 위)를 만들고 붙이기. 씬이 바뀌어도 유지됨
public class StoryEventManager : MonoBehaviour
{
    public static StoryEventManager Instance { get; private set; }

    [SerializeField] private List<LeaveSceneEvent> leaveEvents = new List<LeaveSceneEvent>();

    private readonly HashSet<string> played = new HashSet<string>();
    [SerializeField] private DialogueData openingCutscene;

    // Opening Cutscene = 이 씬에 처음 들어왔을 때 한 번 나오는 대사
    // 매니저는 첫 씬 것 하나만 남고, 다른 씬에 놓인 매니저는 자기 설정(입장 대사, Leave Events)을 넘겨주고 사라짐
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Instance.TakeOver(this);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        homeScene = gameObject.scene.name;   // DontDestroyOnLoad 전에 원래 씬 이름 기억
        DontDestroyOnLoad(gameObject);
    }

    private string homeScene;

    private void Start()
    {
        if (Instance != this) return;
        PlayEnterDialogue(homeScene, openingCutscene);
    }

    private void TakeOver(StoryEventManager other)
    {
        foreach (var ev in other.leaveEvents)
            if (ev != null && !leaveEvents.Exists(e => e.eventId == ev.eventId))
                leaveEvents.Add(ev);

        PlayEnterDialogue(other.gameObject.scene.name, other.openingCutscene);
    }

    private void PlayEnterDialogue(string sceneName, DialogueData dialogue)
    {
        if (dialogue == null) return;
        string key = "enter:" + sceneName;
        if (played.Contains(key)) return;   // 같은 방에 다시 들어오면 안 나옴
        played.Add(key);
        StartCoroutine(PlayWhenReady(dialogue));
    }

    private IEnumerator PlayWhenReady(DialogueData dialogue)
    {
        yield return null;   // 새 씬의 대화창이 준비될 때까지 한 프레임 기다림
        while (SceneTransition.Instance != null && SceneTransition.Instance.IsTransitioning)
            yield return null;   // 화면이 다 밝아진 뒤에 시작
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(dialogue);
    }

    // Door가 씬을 나가기 직전에 호출
    // 재생할 이벤트가 있으면 대사 → 단서 획득 → onDone(씬 이동) 순서로 진행, 없으면 바로 onDone
    public void OnLeaveScene(string toScene, Action onDone)
    {
        string from = SceneManager.GetActiveScene().name;

        LeaveSceneEvent ev = leaveEvents.Find(e =>
            e.fromScene == from &&
            (string.IsNullOrEmpty(e.toScene) || e.toScene == toScene) &&
            !played.Contains(e.eventId));

        if (ev == null)
        {
            onDone?.Invoke();
            return;
        }

        played.Add(ev.eventId);

        Action finish = () =>
        {
            if (ev.clue != null && ClueManager.Instance != null)
                ClueManager.Instance.AddClue(ev.clue);
            onDone?.Invoke();
        };

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(ev.dialogue, finish);
        else
            finish();
    }
}
