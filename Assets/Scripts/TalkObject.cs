using UnityEngine;

// 말 걸기 / 조사만 하는 오브젝트 (단서 없음)
// Dialogue 칸에 대사 파일(DialogueData)을 넣으면 E키로 그 대사가 대화창에 나옴
public class TalkObject : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueData dialogue;
    public string promptMessage => "Press [E] to talk";

    public void Interact(Player player)
    {
        DialogueManager.Instance.StartDialogue(dialogue);
    }
}
