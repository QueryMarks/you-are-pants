using UnityEngine;

public class CannonHurt : CannonState
{

    // Use this for initialization
    public override void Enter()
    {
        base.Enter();
        //Debug.Log("i am cannon and i am so hurt and in pain");
        //enemy.enemyRigid.useGravity = true;
    }
    public override void FixedUpdate()
    {
        enemy.health.stunTimer -= 1;
        if (enemy.health.stunTimer <= 0)
        {
            stateMachine.ChangeState(new CannonIdle());
        }

        
    }
    public override void Exit()
    {
        //enemy.enemyRigid.useGravity = false;
    }

}