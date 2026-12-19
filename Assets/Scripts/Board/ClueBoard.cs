using UnityEngine;
using UnityEngine.EventSystems;

// 단서판. 정해진 두 자리(BoardCard)에 단서를 올리고 "추론하기" 버튼을 누르면 조합해서 새 단서를 얻음
// 자리에 이미 단서가 있으면 새로 놓은 단서로 교체됨
// 사용: 단서판 패널(Image, Raycast Target 켜짐)에 붙이고, Slots에 자리 두 개를 연결
//       추론하기 Button의 On Click()에 ClueBoard.Deduce 연결
public class ClueBoard : MonoBehaviour, IDropHandler
{
    [SerializeField] private BoardCard[] slots = new BoardCard[2];
    [SerializeField] private bool clearAfterSuccess = true;   // 추론에 성공하면 자리 비우기

    // 단서판 위 아무 곳에 놓았을 때
    // 1) 놓은 위치에 자리가 있으면 그 자리  2) 아니면 빈 자리  3) 다 차 있으면 가장 가까운 자리를 교체
    public void OnDrop(PointerEventData e)
    {
        var clue = DragGhost.DraggingClue;
        if (clue == null) return;

        BoardCard target = SlotAt(e.position, e.pressEventCamera);
        if (target == null) target = FirstEmpty();
        if (target == null) target = Nearest(e.position, e.pressEventCamera);

        PlaceClue(clue, target);
    }

    public void PlaceClue(ClueData clue, BoardCard target)
    {
        if (target == null) return;
        if (target.Clue == clue) return;            // 같은 자리에 같은 단서면 그대로

        foreach (var s in slots)
        {
            if (s != null && s != target && s.Clue == clue)
            {
                ShowMessage("이미 다른 자리에 올라가 있는 단서다.");
                return;
            }
        }

        target.Set(clue);                            // 비어 있으면 넣고, 차 있으면 교체
    }

    private BoardCard SlotAt(Vector2 screenPos, Camera cam)
    {
        foreach (var s in slots)
            if (s != null && RectTransformUtility.RectangleContainsScreenPoint(s.Rect, screenPos, cam))
                return s;
        return null;
    }

    private BoardCard FirstEmpty()
    {
        foreach (var s in slots)
            if (s != null && s.IsEmpty) return s;
        return null;
    }

    private BoardCard Nearest(Vector2 screenPos, Camera cam)
    {
        BoardCard best = null;
        float bestDist = float.MaxValue;
        foreach (var s in slots)
        {
            if (s == null) continue;
            Vector2 p = RectTransformUtility.WorldToScreenPoint(cam, s.Rect.position);
            float d = (p - screenPos).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = s; }
        }
        return best;
    }

    // "추론하기" 버튼에 연결
    public void Deduce()
    {
        if (slots.Length < 2 || slots[0] == null || slots[1] == null || slots[0].IsEmpty || slots[1].IsEmpty)
        {
            ShowMessage("단서를 두 개 올려야 추론할 수 있다.");
            return;
        }

        var outcome = ClueManager.Instance.TryCombine(slots[0].Clue, slots[1].Clue, out var combo);

        switch (outcome)
        {
            case CombineOutcome.NewClue:
                // ClueManager가 새 단서를 추가하므로 인벤토리에도 자동으로 나타남
                ShowMessage(string.IsNullOrEmpty(combo.resultMessage)
                    ? $"새 단서를 얻었다: {combo.result.clueName}"
                    : combo.resultMessage);
                if (clearAfterSuccess) ClearBoard();
                PlayAfterDeduce(combo);
                break;

            case CombineOutcome.AlreadyHave:
                ShowMessage("이미 알아낸 사실이다.");
                break;

            default:
                ShowMessage("두 단서 사이에 관계가 없어 보인다.");
                break;
        }
    }

    // 추론 성공 후: 조합에 넣어 둔 대사를 재생하고, 마지막 추론이면 대사가 끝난 뒤 엔딩 선택지를 띄움
    private void PlayAfterDeduce(ClueCombinationData combo)
    {
        System.Action after = () =>
        {
            if (combo.opensEndingChoice && EndingChoiceUI.Instance != null)
                EndingChoiceUI.Instance.Show();
        };

        if (combo.dialogue != null && combo.dialogue.lines.Count > 0 && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(combo.dialogue.lines, after);
        else
            after();
    }

    public void ClearBoard()
    {
        foreach (var s in slots) if (s != null) s.Clear();
    }

    private void ShowMessage(string msg)
    {
        if (!string.IsNullOrEmpty(msg)) Debug.Log(msg);
    }
}
