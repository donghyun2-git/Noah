using UnityEngine;

public class Entity : MonoBehaviour
{
    public StateMachine stateMachine { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public Animator anim { get; private set; }

    private bool facingRight = true;
    public float facingDir { get; private set; } = 1;

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        stateMachine = new StateMachine();
    }
    protected virtual void Start()
    {
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        stateMachine.UpdateActiveState();
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
    }

    public void HandleFlip(float xVelocity)
    {
        if (xVelocity > 0 && !facingRight || xVelocity < 0 && facingRight)
        {
            facingRight = !facingRight;
            facingDir *= -1;
            transform.Rotate(0.0f, 180.0f, 0.0f);
        }
    }
}
