using UnityEngine;

public class Player_FallState : EntityState
{
    public Player_FallState(StateMachine stateMachine, Player player, string animBoolName) : base(stateMachine, player, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        // if Player detecting the ground below, if yes go to idle state 
    }
}
