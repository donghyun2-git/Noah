using System;
using System.Collections.Generic;
using UnityEngine;

public enum CombineOutcome
{
    NoMatch,      // 조합 결과 없음
    NewClue,      // 새 단서 획득
    AlreadyHave   // 이미 가진 결과
}

// 얻은 단서 목록을 관리. 씬에 빈 오브젝트 하나 만들어서 붙이기
public class ClueManager : MonoBehaviour
{
    public static ClueManager Instance { get; private set; }

    [SerializeField] private List<ClueCombinationData> combinations = new();

    [SerializeField]
    private List<ClueData> collected = new();

    [SerializeField]
    private ClueData lastClue;

    [Header("획득 메시지")]
    [SerializeField] private bool showAcquireMessage = true;   // 단서를 얻으면 대화창에 "단서 X을(를) 획득했습니다!" 표시

    public IReadOnlyList<ClueData> Collected => collected;

    public event Action<ClueData> OnClueAdded;    // 새 단서를 얻었을 때 (알림 팝업)
    public event Action<ClueData> OnClueChanged;  // 깨짐/복구 등 상태가 바뀌었을 때 (수첩 갱신)

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool AddClue(ClueData clue)
    {
        if (clue == null || collected.Contains(clue))
            return false;

        collected.Add(clue);
        Debug.Log($"단서 획득: {clue.clueName}");
        OnClueAdded?.Invoke(clue);
        ShowAcquiredMessage(clue);

        // 단서마다 넣어 둔 획득 대사 (조사, 능력, 추론, 문 이벤트 어디서 얻든 똑같이 나옴)
        if (clue.acquireDialogue != null && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(clue.acquireDialogue);

        if (HasClue(lastClue))
        {
            // 최종 장면 연출 시작
        }

        return true;
    }

    // 대화창에 "단서 X을(를) 획득했습니다!" 띄우기 (X는 ClueData의 id, 비어 있으면 파일 이름의 숫자)
    private void ShowAcquiredMessage(ClueData clue)
    {
        if (!showAcquireMessage || DialogueManager.Instance == null) return;

        string number = !string.IsNullOrEmpty(clue.id)
            ? clue.id
            : System.Text.RegularExpressions.Regex.Match(clue.name, @"\d+").Value;

        var line = new DialogueLine
        {
            speaker = "",
            character = "",
            text = $"단서 {number}{Josa(number)} 획득했습니다!"
        };
        DialogueManager.Instance.StartDialogue(new[] { line });
    }

    // 숫자 끝자리 발음에 맞춰 을/를 고르기 (1을, 2를, 3을, 4를, 5를, 6을, 7을, 8을, 9를, 10을, 12를 ...)
    private static string Josa(string number)
    {
        if (string.IsNullOrEmpty(number)) return "을(를)";
        char last = number[number.Length - 1];
        return "2459".IndexOf(last) >= 0 ? "를" : "을";
    }

    public bool HasClue(ClueData clue) => clue != null && collected.Contains(clue);

    public bool HasAll(IEnumerable<ClueData> clues)
    {
        foreach (var c in clues)
            if (!HasClue(c)) return false;
        return true;
    }

    public CombineOutcome TryCombine(ClueData a, ClueData b, out ClueCombinationData usedCombo)
    {
        usedCombo = null;
        if (a == null || b == null || a == b) return CombineOutcome.NoMatch;

        foreach (var combo in combinations)
        {
            if (combo == null || !combo.Matches(a, b)) continue;
            usedCombo = combo;

            if (HasClue(combo.result))
                return CombineOutcome.AlreadyHave;

            AddClue(combo.result);
            return CombineOutcome.NewClue;
        }

        return CombineOutcome.NoMatch;
    }
}
