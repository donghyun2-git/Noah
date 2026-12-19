[System.Serializable]
public class AbilityReaction
{
    public AbilityType ability;               
    public ClueData clue;                     
    public DialogueData dialogue;             
    public DialogueData alreadyFoundDialogue;
    public bool needsPreviousAbility;     
    public AbilityType previousAbility;    
    public DialogueData notReadyDialogue;
}