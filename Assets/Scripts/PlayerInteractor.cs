using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    Player player;
    private IInteractable current;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (Menu.IsPaused) return;
        if (EndingChoiceUI.IsOpen && !DialogueManager.Instance.IsOpen) return;   // 엔딩 중에는 대사 넘기기만 가능

        if (DialogueManager.Instance.IsOpen)
        {
            if (player.input.Player.Interact.WasPressedThisFrame()) DialogueManager.Instance.Next();
            return;   // 대화 중에는 조사나 능력 사용 안 함
        }

        if (current == null) return;

        if (player.input.Player.Interact.WasPressedThisFrame()) current.Interact(player);
        else if (player.input.Player.AbilityX.WasPressedThisFrame()) TryAbility(AbilityType.X);
        else if (player.input.Player.AbilityZ.WasPressedThisFrame()) TryAbility(AbilityType.Z);
    }

    private void TryAbility(AbilityType abilityType)
    {
        if (current is IAbilityInteractable target) target.UseAbility(player, abilityType);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable target)) current = target;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable target) && target == current) current = null;
    }
}
