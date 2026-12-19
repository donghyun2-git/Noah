using System.Collections.Generic;
using UnityEngine;

// 필요한 단서를 모두 가지고 있을 때만 새 단서를 주는 오브젝트
// 예) 2층 연구실 왼쪽 아래 작은 컴퓨터: 단서 3 + 단서 7을 가진 채로 E → 단서 8
//  - 필요한 단서가 없으면   : lockedDialogue  (잠겨 있다)
//  - 필요한 단서가 다 있으면 : unlockedDialogue → 끝나면 rewardClue 획득
//  - 이미 받았으면          : alreadyDialogue (비워 두면 unlockedDialogue를 다시 보여 줌)
public class ConditionalClueObject : MonoBehaviour, IInteractable
{
    [SerializeField] private List<ClueData> requiredClues = new();
    [SerializeField] private ClueData rewardClue;

    [Header("대사")]
    [SerializeField] private DialogueData lockedDialogue;
    [SerializeField] private DialogueData unlockedDialogue;
    [SerializeField] private DialogueData alreadyDialogue;

    public string promptMessage => "Press [E] to interact";

    public void Interact(Player player)
    {
        var cm = ClueManager.Instance;

        if (rewardClue != null && cm.HasClue(rewardClue))
        {
            Show(alreadyDialogue != null ? alreadyDialogue : unlockedDialogue);
            return;
        }

        if (!cm.HasAll(requiredClues))
        {
            Show(lockedDialogue);
            return;
        }

        Show(unlockedDialogue, () =>
        {
            if (rewardClue != null) cm.AddClue(rewardClue);
        });
    }

    private void Show(DialogueData d, System.Action onFinished = null)
    {
        if (d == null || d.lines.Count == 0) { onFinished?.Invoke(); return; }
        DialogueManager.Instance.StartDialogue(d.lines, onFinished);
    }
}
