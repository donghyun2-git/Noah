using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClueSlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image icon;
    public ClueData clue { get; private set; }

    public void Set(ClueData clue)
    {
        this.clue = clue;
        icon.enabled = clue != null;
        if (clue != null)
        {
            icon.sprite = clue.icon;
            icon.color = Color.white;
        }

    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (clue == null) return;
        DragGhost.Instance.Begin(clue, e.position);
    }

    public void OnDrag(PointerEventData e)
    {
        if (clue != null) DragGhost.Instance.Move(e.position);
    }

    public void OnEndDrag(PointerEventData e)
    {
        DragGhost.Instance.End();
    }
}
