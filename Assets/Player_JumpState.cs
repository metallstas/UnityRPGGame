using UnityEditor.Tilemaps;
using UnityEngine;

public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(StateMachine stateMachine, Player player, string animBoolName) : base(stateMachine, player, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //make obj go up, increase Y velocity
        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();

        if (rb.linearVelocity.y < 0)
            stateMachine.ChangeState(player.fallState);

        // if Y velocity goes down, character falling, transfer to fall state
    }
}
