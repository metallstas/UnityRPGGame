using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }

    public PlayerInputSet input { get; private set; }
    private StateMachine stateMachine;
    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }

    [Header("Movment Details")]

    public float moveSpeed = 8.0f;
    public float jumpForce = 5f;

    private bool facingRight = true;
    public Vector2 moveInput { get; private set; }



    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stateMachine = new StateMachine();
        input = new PlayerInputSet();

        idleState = new Player_IdleState(stateMachine, this, "idle");
        moveState = new Player_MoveState(stateMachine, this, "move");
        jumpState = new Player_JumpState(stateMachine, this, "jumpFall");
        fallState = new Player_FallState(stateMachine, this, "jumpFall");
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Movment.performed += context => moveInput = context.ReadValue<Vector2>();
        input.Player.Movment.canceled += context => moveInput = Vector2.zero;
    }

    private void OnDisable()
    {
        input.Disable();


    }

    private void Start()
    {
        stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        stateMachine.UpdateActiveState();
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }

    private void HandleFlip(float xVelocity)
    {
        if (xVelocity > 0 && !facingRight)
            Flip();
        else if (xVelocity < 0 && facingRight)
            Flip(); 
    }

    private void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }
}
