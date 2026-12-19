using System;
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

    private void Start()
    {
        if (Instance != this) return;
        if (openingCutscene != null && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(openingCutscene.lines);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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

        if (ev.dialogue != null && ev.dialogue.lines.Count > 0 && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(ev.dialogue.lines, finish);
        else
            finish();
    }
}
