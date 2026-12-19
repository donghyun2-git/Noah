using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class DragGhost : MonoBehaviour
{
    public static DragGhost Instance { get; private set; }
    public static ClueData DraggingClue { get; private set; }

    private Image image;
    private RectTransform rect;
    private Canvas canvas;

    private void Awake()
    {
        Instance = this;
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>().rootCanvas;

        image.raycastTarget = false;   
        image.preserveAspect = true;
        image.enabled = false;       
    }

    public void Begin(ClueData clue, Vector2 screenPos)
    {
        DraggingClue = clue;
        image.sprite = clue.icon;
        image.enabled = true;
        transform.SetAsLastSibling(); 
        Move(screenPos);
    }

    public void Move(Vector2 screenPos)
    {
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            rect.position = screenPos;
        }
        else
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)rect.parent, screenPos, canvas.worldCamera, out var world);
            rect.position = world;
        }
    }

    public void End()
    {
        DraggingClue = null;
        image.enabled = false;
    }
}
