using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 단서판의 "고정된 자리" 하나. 인벤토리 단서를 놓으면 이 자리에 표시되고, 다른 단서를 놓으면 교체됨
// 구성: 배경 Image(Raycast Target 켜짐) + 이 스크립트
//       └ Icon(Image), Name(TMP_Text) — 둘 다 Raycast Target 끄기
public class BoardCard : MonoBehaviour, IDropHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private string emptyText = "";   // 비어 있을 때 보일 글자 (예: "단서를 놓으세요")

    public ClueData Clue { get; private set; }
    public bool IsEmpty => Clue == null;
    public RectTransform Rect => (RectTransform)transform;

    private ClueBoard board;

    private void Awake()
    {
        board = GetComponentInParent<ClueBoard>(true);
        Clear();
    }

    public void Set(ClueData clue)
    {
        Clue = clue;
        if (icon != null)
        {
            icon.sprite = clue.icon;
            icon.enabled = clue.icon != null;
            icon.preserveAspect = true;
        }
        if (nameText != null) nameText.text = clue.clueName;
    }

    public void Clear()
    {
        Clue = null;
        if (icon != null) icon.enabled = false;
        if (nameText != null) nameText.text = emptyText;
    }

    // 인벤토리 단서를 이 자리 위에 바로 놓았을 때: 이 자리에 넣기 (이미 있으면 교체)
    public void OnDrop(PointerEventData e)
    {
        var clue = DragGhost.DraggingClue;
        if (clue != null && board != null) board.PlaceClue(clue, this);
    }
}
