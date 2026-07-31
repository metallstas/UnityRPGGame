using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim { get; private set; }

    private PlayerInputSet input;
    private StateMachine stateMachine;

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }

    public Vector2 moveInput { get; private set; }

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();

        stateMachine = new StateMachine();
        input = new PlayerInputSet();

        idleState = new Player_IdleState(stateMachine, this, "idle");
        moveState = new Player_MoveState(stateMachine, this, "move");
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
}
