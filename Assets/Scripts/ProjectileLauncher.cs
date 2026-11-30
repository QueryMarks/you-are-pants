using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Transform player;                //In the editor you had this filled in with something. It was labled ThePlayer.transform, yet it was the PREFAB'S transform, not the active player. 
                                            //I removed that so the null check in Start actually works - ME

    public float projectileSpeed = 10f;
    public float fireRate = 2f;
    public float range = 10f;

    public bool shootAt80Degrees = false;

    private float nextFireTime;

    void Start()
    {
        if(player == null)
        {
            //This is also unsafe, you should be saving the Game Object then getting the transform.
            //If the gameobject is null, you do null.transform which crashes - ME
            player = GameObject.FindGameObjectWithTag("ThePlayer").transform;

            if (player == null)
            {
                Debug.LogError("Shooter Enemy's Projectile Launcher failed to find ThePlayer gameobject!");
                return;
            }
        }
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if(distance<=range && Time.time>=nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            //NEVER SILENTLY FAIL! - ME
            Debug.Log("Projectile prefab and or fire point is NULL!");
            return;
        }
        

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );
        SoundEffectManager.Play("ProjectileShoot");
        Damager damager = projectile.GetComponent<Damager>();
        if (damager != null)
        {
            damager.owner = gameObject;
            damager.damageAlign = DMG_ALIGN.ENEMYDMG;
        }
        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        Vector3 direction;      //Not currently being used - ME

        if (shootAt80Degrees)
        {
            // 80 degrees from the X axis
            float angle = 80f * Mathf.Deg2Rad;
            direction = new Vector3(
                Mathf.Cos(angle),
                Mathf.Sin(angle),
                0f
            ).normalized;
        }
        else
        {
            direction = Vector3.left;
        }

        //Direction was never used. Did you intend to replace the Vector3.left with it? - ME
        rb.linearVelocity = Vector3.left * projectileSpeed;
    }
}
