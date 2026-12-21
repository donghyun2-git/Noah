using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class CharacterPortrait
{
    public string character;   
    public Sprite portrait;
}

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    public bool IsOpen { get; private set; }
    public event System.Action<DialogueLine> OnLineShown;   // 대사 한 줄이 나올 때마다 (엔딩 배경 바꿀 때 사용)

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private float charsPerSecond = 30f;
    [SerializeField] private Image portrait;

    [SerializeField] private List<CharacterPortrait> portraits = new();

    private readonly Queue<DialogueLine> lines = new();
    private System.Action onFinished;
    private Coroutine typing;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        if (portrait != null) portrait.enabled = false;   // 초상화는 대화창 밖(뒤)에 있으니 따로 숨김
    }

    private Sprite FindPortrait(DialogueLine line)
    {
        if (line.portrait != null) return line.portrait;              
        if (string.IsNullOrEmpty(line.character)) return null;       
        var p = portraits.Find(x => x.character == line.character);
        return p != null ? p.portrait : null;
    }

    // 대화 시작: 대사 파일(DialogueData)을 넘기면 그 안의 대사들이 순서대로 대화창에 나옴
    // 대사 파일이 비어 있거나 없으면 대화창 없이 finished만 바로 실행
    public void StartDialogue(DialogueData data, System.Action finished = null)
    {
        if (data == null || data.lines == null || data.lines.Count == 0)
        {
            finished?.Invoke();
            return;
        }
        StartDialogue(data.lines, finished);
    }

    // 코드에서 즉석으로 만든 대사용 (예: "단서 X를 획득했습니다!")
    public void StartDialogue(IEnumerable<DialogueLine> newLines, System.Action finished = null)
    {
        // 이미 대화 중이면 지금 대사 뒤에 이어 붙이고, 끝났을 때 할 일도 순서대로 실행
        // (예: "단서 획득" 메시지 → 이어서 추론 대사)
        if (IsOpen)
        {
            foreach (var l in newLines) lines.Enqueue(l);
            if (finished != null)
            {
                var previous = onFinished;
                onFinished = () => { previous?.Invoke(); finished(); };
            }
            return;
        }

        lines.Clear();
        foreach (var l in newLines) lines.Enqueue(l);
        onFinished = finished;
        IsOpen = true;
        panel.SetActive(true);
        ShowNext();
    }

    public void Next()
    {
        if (typing != null)
        {
            StopCoroutine(typing);
            typing = null;
            bodyText.maxVisibleCharacters = int.MaxValue;
            return;
        }
        ShowNext();
    }

    private void ShowNext()
    {
        if (lines.Count == 0) { Close(); return; }
        var line = lines.Dequeue();
        nameText.text = line.speaker;
        OnLineShown?.Invoke(line);

        if (portrait != null)
        {
            var sprite = FindPortrait(line);
            portrait.sprite = sprite;
            portrait.enabled = sprite != null;
        }

        typing = StartCoroutine(Type(line.text));
    }

    private IEnumerator Type(string text)
    {
        bodyText.text = text;
        bodyText.maxVisibleCharacters = 0;
        bodyText.ForceMeshUpdate();
        int total = bodyText.textInfo.characterCount;
        for (int i = 1; i <= total; i++)
        {
            bodyText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(1f / charsPerSecond);
        }
        typing = null;
    }

    private void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        if (portrait != null) portrait.enabled = false;   // 대화가 끝나면 초상화도 숨김
        var callback = onFinished;
        onFinished = null;
        callback?.Invoke();
    }
}