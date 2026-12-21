using UnityEngine;

// 단서 하나 = 파일 하나. Project 창 우클릭 → Create → Mystery → Clue
[CreateAssetMenu(menuName = "Mystery/Clue", fileName = "Clue_")]
public class ClueData : ScriptableObject
{
    public string id;                 // 예: "broken_phone"
    public string clueName;           // 수첩에 보이는 이름
    [TextArea(2, 5)] public string description;
    public Sprite icon;

    [TextArea(1, 3)] public string corruptedDescription = "기록이 지워져 있다.";

    [Header("획득했을 때 대사")]
    public DialogueData acquireDialogue;   // 이 단서를 얻으면 "단서 X를 획득했습니다!" 다음에 대화창에 나옴 (비워 두면 없음)
}
