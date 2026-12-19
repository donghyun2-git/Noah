using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Mystery/Dialogue", fileName = "Dialogue_")]
public class DialogueData : ScriptableObject
{
    public List<DialogueLine> lines = new();
}