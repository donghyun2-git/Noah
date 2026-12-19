using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x == 0 && player.moveInput.y == 0)
        {
            player.SetVelocity(0, 0);
            stateMachine.ChangeState(player.idleState);
            return; // 멈춘 프레임에는 방향 값을 (0, 0)으로 덮어쓰지 않음 → 마지막 방향 유지
        }

        anim.SetFloat("moveX", player.moveInput.x);
        anim.SetFloat("moveY", player.moveInput.y);

        player.SetVelocity(player.moveInput.x * player.moveSpeed, player.moveInput.y * player.moveSpeed);
    }
}
