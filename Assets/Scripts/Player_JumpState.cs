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

        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();

        //We need to be surewe are not in jump attack state when we transfer to fall state
        if (rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState)
            stateMachine.ChangeState(player.fallState);

    }
}
