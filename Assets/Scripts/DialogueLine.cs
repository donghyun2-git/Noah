using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    public string character;
    public Sprite portrait;
    [TextArea(2, 4)] public string text;
}
