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

    private TextMeshProUGUI tmp;

    private GameObject hpCon;
    private RectTransform rect;

    private float currentHealth;
    private float maxHealth;
    [SerializeField] FloatingHealthBar healthBar;

    [SerializeField] GameObject hpPickup;
    [SerializeField] GameObject invinciblePickup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectsWithTag("ThePlayer")[0];

            if (player == null)
            {
                Debug.LogError("Failed to find the player!");
            }
        }
        health = this.gameObject.GetComponent<Health>();
        animator = GetComponent<Animator>();
        stateMachine = GetComponent<StateMachine>();
        enemyRigid = GetComponent<Rigidbody>();
        myObject = this.gameObject;

        if (hpPickup == null)
        {
            hpPickup = Resources.Load<GameObject>("Pickups/PickupHealth");

            if (hpPickup == null)
            {
                Debug.LogError("Enemy does not have access to the HP Pickup Prefab!");
            }

        }

        if (invinciblePickup == null)
        {
            invinciblePickup = Resources.Load<GameObject>("Pickups/PickupInvincible");

            if (invinciblePickup == null)
            {
                Debug.LogError("Enemy does not have access to the Invincible Pickup Prefab!");
            }
        }



        //Debug.Log("NAME: "+myObject.name+"\nPosition: " + myObject.transform.position);
        maxHealth = health.GetHealth();
        currentHealth = maxHealth;

        hpCon = new GameObject("Enemy HP");
        hpCon.transform.SetParent(GameObject.FindWithTag("HUD").transform, (Transform)null);
        tmp = hpCon.AddComponent<TextMeshProUGUI>();

        // tmp.text = currentHealth.ToString() + "/" + maxHealth.ToString();
        healthBar.UpdateHealthBar(currentHealth, maxHealth);

        tmp.fontSize = 36;
        tmp.color = Color.white;
        tmp.transform.localPosition = new Vector3(myObject.transform.position.x, myObject.transform.position.y + 1.5f, myObject.transform.position.z);//new Vector3(0, 1.5f, 0);
                                                                                                                                                      //Debug.Log(tmp.transform.position);

        tmp.transform.rotation = Quaternion.identity;
        tmp.alignment = TextAlignmentOptions.Center;

        rect = hpCon.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300, 100);
        rect.anchoredPosition = Vector2.zero;
        rect.transform.localPosition = new Vector3(myObject.transform.position.x, myObject.transform.position.y + 1.5f, myObject.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {


    }

    void FixedUpdate()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(myObject.transform.position + new Vector3(0, 1.5f, 0));
        currentHealth = health.GetHealth();
        // tmp.text = currentHealth.ToString() + "/" + maxHealth.ToString();
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
        rect.position = screenPos;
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
        if (healthBar != null)
        {
            Vector3 s = healthBar.transform.localScale;
            s.x = Mathf.Abs(s.x) * facing;
            healthBar.transform.localScale = s;
        }
    }

    public void KillUI()
    {
        Destroy(tmp);//.gameObject.SetActive(false);
        Destroy(hpCon);//.SetActive(false);
        Destroy(gameObject);//.SetActive(false);
    }

}