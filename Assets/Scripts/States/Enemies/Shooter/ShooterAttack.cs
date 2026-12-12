using UnityEngine;

public class ShooterAttack : ShooterState
{
    int timer = 0;

    public override void Enter()
    {
        base.Enter();
        timer = 0;

        shoot.hitbox.SetActive(true);
        shoot.animator.SetTrigger("Attack");

        Vector3 direction = Vector3.Normalize(enemy.player.transform.position - enemy.transform.position);
        enemy.enemyRigid.linearVelocity = direction * shoot.attackSpeed;

        Shoot();
    }

    public override void FixedUpdate()
    {
        timer += 1;
        if (timer >= 45)
        {
            stateMachine.ChangeState(new ShooterIdle());
        }
    }

    public override void Exit()
    {
        shoot.animator.SetTrigger("Idle");
        shoot.hitbox.SetActive(false);
    }

    public void Shoot()
    {
        if (shoot.projectilePrefab == null || shoot.firePoint == null || enemy.player == null)
        {
            Debug.LogWarning("Missing projectilePrefab, firePoint, or player reference on ShooterEnemy!");
            return;
        }


        Vector3 aimDirection = (enemy.player.transform.position - shoot.firePoint.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(aimDirection);


        GameObject projectile = Object.Instantiate(
        shoot.projectilePrefab,
        shoot.firePoint.position,
        lookRotation
        );

        SoundEffectManager.Play("ProjectileShoot");


        Damager damager = projectile.GetComponent<Damager>();
        if (damager != null)
        {
            damager.owner = shoot.gameObject;
            damager.damageAlign = DMG_ALIGN.ENEMYDMG;
        }


        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = aimDirection * shoot.projectileSpeed;
        }
    }
}