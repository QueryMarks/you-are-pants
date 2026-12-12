using UnityEngine;
using UnityEngine.WSA;

public class ShooterEnemy : Enemy
{
    public float chaseDistance = 7;
    public float attackDistance = 9;
    public float chaseSpeed;
    public float attackSpeed;
    public float fireRate = 1;
    public float projectileSpeed = 10f;

    public GameObject hitbox;
    public GameObject projectilePrefab;
    public Transform firePoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        base.Start();
        stateMachine.StateInit(new ShooterIdle());


    }

    // Update is called once per frame
    void Update()
    {

    }
}