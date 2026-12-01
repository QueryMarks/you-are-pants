using UnityEngine;

public class CannonAttack : CannonState
{
    int timer = 0;
    bool once = true;
    Vector3 startAttackPos = Vector3.zero;
    

    // Use this for initialization
    public override void Enter()
    {
        base.Enter();
        //cannon.hitbox.SetActive(true);
        cannon.animator.SetTrigger("Attack");
        //enemy.enemyRigid.linearVelocity = Vector3.Normalize(enemy.player.transform.position - enemy.transform.position) * cannon.attackSpeed;
    }
    public override void FixedUpdate()
    {
        GameObject proj;
        Damager dam;
        ProjectileEnemy pe;

        proj = GameObject.Instantiate(cannon.projectilePrefab,cannon.projSpawn.transform.position,Quaternion.identity);
        dam = proj.GetComponent<Damager>();

        if(dam != null)
        {
            dam.owner = cannon.gameObject;
        }
        else
        {
            Debug.LogError("Projectile does not have a Damager Component!");
        }

        Object.Destroy(proj,cannon.projLife);

        pe = proj.GetComponent<ProjectileEnemy>();

        if(pe != null)
        {
            pe.setSpeed(new Vector2(cannon.projSpeed,0));
            pe.setShotSpot(cannon.player.transform.position);
        }
        else
        {
            Debug.LogError("Projectile does not have Enemy Projectile Script!");
        }

       
        
        stateMachine.ChangeState(new CannonIdle());
    }
    public override void Exit()
    {
        cannon.animator.SetTrigger("Idle");
        //cannon.hitbox.SetActive(false);
    }

}