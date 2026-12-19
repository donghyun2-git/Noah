using System.Collections.Generic;
using UnityEngine;

public class TalkObject : MonoBehaviour, IInteractable
{
    [SerializeField] private List<DialogueLine> lines;
    public string promptMessage => "Press [E] to talk";

    public void Interact(Player player)
    {
        DialogueManager.Instance.StartDialogue(lines);
    }
}
