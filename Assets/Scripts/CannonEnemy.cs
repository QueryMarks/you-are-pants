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
        if (player == null || animator == null)
        {
            return;
        }
        float dist = Mathf.Abs(transform.position.x - player.transform.position.x);
        animator.SetBool("IsInRange", dist <= chaseDistance);
    }
}
