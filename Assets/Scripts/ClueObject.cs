using System.Collections.Generic;
using UnityEngine;

public class ClueObject : MonoBehaviour, IInteractable
{
    [SerializeField]
    private ClueData data;
    [SerializeField] private DialogueData dialogue;
    public string promptMessage => "Press E to interact with the clue object.";

    public void Interact(Player player)
    {
        if (ClueManager.Instance.HasClue(data))
        {
            Debug.Log("You already have this clue.");
            return;
        }

        Show(dialogue, () => ClueManager.Instance.AddClue(data));
    }

    private void Show(DialogueData d, System.Action onFinished = null)
    {
        if (d == null || d.lines.Count == 0) { onFinished?.Invoke(); return; }
        DialogueManager.Instance.StartDialogue(d.lines, onFinished);
    }
}
