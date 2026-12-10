using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public abstract class Enemy : MonoBehaviour
{
    public Health health;
    public Animator animator;
    public Rigidbody enemyRigid;
    public StateMachine stateMachine;
    private GameObject myObject;
    public GameObject player;
    public int facing = 1;
    private Transform hpBar;
    private Transform hpFill;
    private float barHeight;
    private float maxHealth;

    [SerializeField] GameObject hpPickup;
    [SerializeField] GameObject invinciblePickup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        if(player == null)
        {
            player = GameObject.FindGameObjectsWithTag("ThePlayer")[0];

            if(player == null)
            {
                Debug.LogError("Failed to find the player!");
            }
        }
        health = this.gameObject.GetComponent<Health>();
        animator = GetComponent<Animator>();
        stateMachine = GetComponent<StateMachine>();
        enemyRigid = GetComponent<Rigidbody>();
        myObject = this.gameObject;

        if(hpPickup == null)
        {
            hpPickup = Resources.Load<GameObject>("Pickups/PickupHealth");

            if(hpPickup == null)
            {
                Debug.LogError("Enemy does not have access to the HP Pickup Prefab!");
            }
            
        }

        if(invinciblePickup == null)
        {
            invinciblePickup = Resources.Load<GameObject>("Pickups/PickupInvincible");

            if(invinciblePickup == null)
            {
                Debug.LogError("Enemy does not have access to the Invincible Pickup Prefab!");
            }
        }
        maxHealth = health.GetHealth();
        CreateHealthBar();
    }
    void CreateHealthBar()
    {
        hpBar = new GameObject(name + " HP Bar").transform;
        SpriteRenderer back = hpBar.gameObject.AddComponent<SpriteRenderer>();
        back.sprite = Resources.Load<Sprite>("EnemyHP/hp_back");
        back.sortingOrder = 50;

        hpFill = new GameObject("Fill").transform;
        hpFill.SetParent(hpBar, false);
        hpFill.localPosition = new Vector3(-8f / 24f, 0f, -0.01f);
        SpriteRenderer fill = hpFill.gameObject.AddComponent<SpriteRenderer>();
        fill.sprite = Resources.Load<Sprite>("EnemyHP/hp_fill");
        fill.sortingOrder = 51;
        barHeight = GetComponentInChildren<SpriteRenderer>().bounds.max.y - transform.position.y + 0.25f;
    }
    void LateUpdate()
    {
        hpBar.position = transform.position + Vector3.up * barHeight;
        hpFill.localScale = new Vector3(Mathf.Clamp01(health.GetHealth() / maxHealth), 1f, 1f);
    }
    public void Die()
    {
        //Debug.Log("dying");
        int choice = Random.Range(0, 10);
        GameObject pickup;
        if (choice <= 7)
        {
            pickup = Instantiate(hpPickup);
        }
        else
        {
            pickup = Instantiate(invinciblePickup);
        }
        if (pickup != null)
        {
            pickup.transform.position = transform.position;
        }


        health.BasicDie();
    }
    public void Face(bool faceRight)
    {
        if (faceRight)
        {
            facing = 1;
            
        }
        else
        {

            facing = -1;
        }
        myObject.transform.localScale = new Vector3(facing, 1, 1);
    }

    public void KillUI()
    {
        Destroy(gameObject);
    }
    void OnDestroy()
    {
        if (hpBar != null)
        {
            Destroy(hpBar.gameObject);
        }
    }
}