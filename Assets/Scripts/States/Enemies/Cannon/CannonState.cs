using UnityEngine;
using System.Collections;

public class CannonState : EnemyState
{
    public CannonEnemy cannon;

    public override void Enter()
    {
        base.Enter();
        if (enemy is CannonEnemy)
        {
            cannon = (CannonEnemy)enemy;

            if(cannon.projectilePrefab == null)
            {
                Debug.LogError("Cannon Enemy does not have a projectile to shoot!");
            }
        }
        
    }
    public override void FixedUpdate()
    {

    }

    public override void TakeDamage(Damager damager)
    {
        if (!myObject.GetComponent<Health>().LoseHealth(damager.damage))
        {
            //Debug.Log("I AM A CANNON ENEMY, AND I HAVE DIED.");
            //enemy.Die();
            enemy.Die();
        }
        enemy.health.TakeKnockback(damager);
        stateMachine.ChangeState(new CannonHurt());
    }
}
