using UnityEngine;

public class Player_MoveState : EntityState
{
    public Player_MoveState(StateMachine stateMachine, Player player, string stateName) : base(stateMachine, player, stateName)
    {
    }

    public override void Update()
    {
        
        base.Update();

        if (Input.GetKeyDown(KeyCode.G))
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
