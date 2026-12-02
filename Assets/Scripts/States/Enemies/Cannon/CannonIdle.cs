using UnityEngine;
using System.Collections;
using System.Threading;

public class CannonIdle : CannonState
{

    public override void Enter()
    {
        base.Enter();
        
    }
    public override void FixedUpdate()
    {
        float dist = Mathf.Abs(enemy.gameObject.transform.position.x - enemy.player.gameObject.transform.position.x);
        //Debug.Log(dist);
        if (dist <= cannon.chaseDistance && Time.time >= cannon._nextFire)
        {
            cannon._nextFire = Time.time + cannon.fireRate;
            //Attack the player when they are near - ME
            stateMachine.ChangeState(new CannonAttack());
        }
        else
        {
            //enemy.enemyRigid.linearVelocity = new Vector3(Mathf.Sin(Time.fixedTime), 0, 0);
        }

        
    }
}
