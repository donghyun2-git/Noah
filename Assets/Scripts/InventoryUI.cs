using UnityEngine;
using UnityEngine.InputSystem;

// I키: 인벤토리 열고 닫기 / T키: 단서판 열고 닫기 (단서 12개를 다 모았으면 T키로 엔딩 시작)
// 이 스크립트는 항상 켜져 있는 InventoryCanvas에 붙어 있어야 함
public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [SerializeField] private GameObject inventory;
    [SerializeField] private GameObject clueBoard;
    [SerializeField] private Transform slotGrid;
    [SerializeField] private ClueSlotUI[] clueSlots;

    [Header("엔딩")]
    [SerializeField] private DialogueData endingImageDialogue;   // 단서 12개 + T키 → 삽화가 나올 때 같이 뜨는 대사
    [SerializeField] private DialogueData endingFinalDialogue;   // 검은 화면에서 선택지 전에 나오는 대사 (비우면 바로 선택지)
    [SerializeField] private DialogueData acceptEndingDialogue;  // 받아들인다 → Dialogue_엔딩1
    [SerializeField] private DialogueData rejectEndingDialogue;  // 거절한다 → Dialogue_엔딩2

    // 인벤토리나 단서판 중 하나라도 열려 있으면 true (이동, 조사 막을 때 사용)
    public bool IsOpen => inventory.activeSelf || clueBoard.activeSelf;
    public bool IsClueBoardOpen => clueBoard != null && clueBoard.activeSelf;   // 추리 음악용

    private void Awake()
    {
        Instance = this;
        clueSlots = slotGrid.GetComponentsInChildren<ClueSlotUI>(true);
        inventory.SetActive(false);
        clueBoard.SetActive(false);
    }

    private void Start()
    {
        ClueManager.Instance.OnClueAdded += HandleClueAdded;
        Refresh();
    }

    private void OnDestroy()
    {
        if (ClueManager.Instance != null)
            ClueManager.Instance.OnClueAdded -= HandleClueAdded;
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (SceneTransition.Instance != null && SceneTransition.Instance.IsTransitioning) return;
        if (Menu.IsPaused) return;
        if (EndingChoiceUI.IsOpen) return;   // 엔딩 중에는 인벤토리/단서판 안 열림

        if (kb.iKey.wasPressedThisFrame)
        {
            bool open = !inventory.activeSelf;
            inventory.SetActive(open);
            if (open) Refresh();
        }

        if (kb.tKey.wasPressedThisFrame)
        {
            // 단서 12개를 다 모았으면 단서판 대신 엔딩 시작
            if (EndingChoiceUI.HasAllClues())
            {
                bool talking = DialogueManager.Instance != null && DialogueManager.Instance.IsOpen;
                if (talking) return;              // 대화가 끝난 뒤에 다시 T

                inventory.SetActive(false);
                clueBoard.SetActive(false);
                EndingChoiceUI.Begin(endingImageDialogue, endingFinalDialogue, acceptEndingDialogue, rejectEndingDialogue);
                return;
            }

            clueBoard.SetActive(!clueBoard.activeSelf);
        }
    }

    private void HandleClueAdded(ClueData data) => Refresh();

    private void Refresh()
    {
        var clues = ClueManager.Instance.Collected;
        for (int i = 0; i < clueSlots.Length; i++)
            clueSlots[i].Set(i < clues.Count ? clues[i] : null);   // 빈칸은 아이콘 끄기
    }
}
