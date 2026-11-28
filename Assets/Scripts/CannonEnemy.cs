using UnityEngine;

public class CannonEnemy : Enemy
{
    public GameObject projectilePrefab;
    public float fireRate;
    public float _nextFire = 0f;  

    public float projSpeed;
    public float projLife = 2f;
    public GameObject projSpawn = null;
    public float chaseDistance;
    public GameObject hitbox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        stateMachine.StateInit(new CannonIdle());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
