using System.Collections.Generic;
using UnityEngine;

public class AbilityClueObject : MonoBehaviour, IAbilityInteractable, IInteractable
{
    [SerializeField] private DialogueData normalDialogue;        
    [SerializeField] private DialogueData wrongAbilityDialogue;  
    [SerializeField] private List<AbilityReaction> reactions = new();
    
    private readonly HashSet<AbilityType> usedAbilities = new();

    public string promptMessage => "Press [E] to interact";

    public void Interact(Player player) => Show(normalDialogue);

    public void UseAbility(Player player, AbilityType abilityType)
    {
        var reaction = reactions.Find(r => r.ability == abilityType);

        if (reaction == null)
        {
            Show(wrongAbilityDialogue);
            return;
        }

        if (reaction.needsPreviousAbility && !usedAbilities.Contains(reaction.previousAbility))
        {
            Show(reaction.notReadyDialogue);
            return;
        }

        usedAbilities.Add(abilityType);

        if (reaction.clue != null && ClueManager.Instance.HasClue(reaction.clue))
        {
            Show(reaction.alreadyFoundDialogue);
            return;
        }

        Show(reaction.dialogue, () =>
        {
            if (reaction.clue != null) ClueManager.Instance.AddClue(reaction.clue);
        });
    }

    private void Show(DialogueData data, System.Action onFinished = null)
    {
        if (data == null || data.lines.Count == 0) { onFinished?.Invoke(); return; }
        DialogueManager.Instance.StartDialogue(data.lines, onFinished);
    }
}