using Unity.VisualScripting;
using UnityEngine;

public class Player : Entity
{
    public PlayerInputSet input { get; private set; }

    [Header("Movement details")]
    public float moveSpeed;
    public Vector2 moveInput { get; private set; }


    #region PlayerState
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }

    #endregion


    protected override void Awake()
    {
        base.Awake();

        input = new PlayerInputSet();

        idleState = new PlayerIdleState(this, stateMachine, "idle");
        moveState = new PlayerMoveState(this, stateMachine, "move");
    }

    protected virtual void OnEnable()
    {
        input.Enable();
    }

    protected virtual void OnDisable()
    {
        input.Disable();
    }

    protected virtual void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
    }

    void Update()
    {
        moveInput = input.Player.Move.ReadValue<Vector2>();

        bool blocked = (SceneTransition.Instance != null && SceneTransition.Instance.IsTransitioning)
            || (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen)
            || Menu.IsPaused || EndingChoiceUI.IsOpen;

        if (blocked) moveInput = Vector2.zero;

        base.Update();

    }

}
