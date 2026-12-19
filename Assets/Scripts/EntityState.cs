using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected string animBoolName;

    protected Animator anim;
    protected Rigidbody2D rb;

    public EntityState(StateMachine stateMachine, string animBoolName)
    {
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        // Code to execute when entering the state
        anim.SetBool(animBoolName, true);
    }

    public virtual void Update()
    {
        // Code to execute during the state update
    }

    public virtual void Exit()
    {
        // Code to execute when exiting the state
        anim.SetBool(animBoolName, false);
    }
}
