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

    public float bobHeight = 0.2f;  //how far the cannon moves up and down while idle
    public float bobSpeed = 2f;     //how fast it moves up and down
    private Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        startPos = transform.position;
        stateMachine.StateInit(new CannonIdle());
    }

    // Update is called once per frame
    void Update()
    {
        //Tell the animator if the player is close (LauncherIdle <-> LauncherFixed)
        float dist = Mathf.Abs(transform.position.x - player.transform.position.x);
        animator.SetBool("IsInRange", dist <= chaseDistance);

        //Move up and down only while in LauncherIdle, otherwise stay in place
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("LauncherIdle"))
        {
            transform.position = startPos + new Vector3(0, Mathf.Sin(Time.time * bobSpeed) * bobHeight, 0);
        }
        else
        {
            transform.position = startPos;
        }
    }
}
