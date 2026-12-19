using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public string promptMessage => "Press E to interact with the door.";
    [SerializeField] private string targetScene;
    [SerializeField] private string spawnId;
    [SerializeField] private ClueData checkClue;

    public void Interact(Player player)
    {
        if (!CanPassed(checkClue)) return;

        // 나가는 순간 재생할 이야기 이벤트가 있으면 먼저 재생하고, 끝나면 씬 이동
        if (StoryEventManager.Instance != null)
            StoryEventManager.Instance.OnLeaveScene(targetScene, GoToTarget);
        else
            GoToTarget();
    }

    private void GoToTarget()
    {
        Debug.Log("change Scene");
        SceneTransition.Instance.LoadScene(targetScene, spawnId);
    }

    private bool CanPassed(ClueData clue)
    {
        if (clue == null) return true;
        return ClueManager.Instance.HasClue(clue);
    }
}
