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
        /*
        bool isFixed = cannon.animator.GetCurrentAnimatorStateInfo(0).IsName("LauncherFixed") && !cannon.animator.IsInTransition(0);
        if (dist <= cannon.chaseDistance && Time.time >= cannon._nextFire && isFixed)
        {
            cannon._nextFire = Time.time + cannon.fireRate;
            //Attack the player when they are near - ME
            stateMachine.ChangeState(new CannonAttack());
        }
        else if (dist > cannon.chaseDistance)
        {
            //Player left, so forget any shot that was waiting
            cannon.animator.ResetTrigger("Shoot");
        }
        */

        if (dist <= cannon.chaseDistance && Time.time >= cannon._nextFire)
        {
            cannon._nextFire = Time.time + cannon.fireRate;
            //Attack the player when they are near - ME
            stateMachine.ChangeState(new CannonAttack());
        }


    }
}
