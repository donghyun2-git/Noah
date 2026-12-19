using UnityEngine;

// 단서 A + 단서 B = 결과. Project 창 우클릭 → Create → Mystery → Clue Combination
[CreateAssetMenu(menuName = "Mystery/Clue Combination", fileName = "Combo_")]
public class ClueCombinationData : ScriptableObject
{
    public ClueData clueA;
    public ClueData clueB;
    public ClueData result;
    [TextArea(1, 3)] public string resultMessage;

    [Header("추론 성공 후")]
    public DialogueData dialogue;        // 추론에 성공하면 재생할 대사 (비워 두면 없음)
    public bool opensEndingChoice;       // 마지막 추론이면 체크: 대사가 끝난 뒤 엔딩 선택지를 띄움

    // 순서와 상관없이 A+B, B+A 모두 맞으면 true
    public bool Matches(ClueData a, ClueData b)
    {
        return (a == clueA && b == clueB) || (a == clueB && b == clueA);
    }
}
