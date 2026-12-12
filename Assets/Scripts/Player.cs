using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class Player : MonoBehaviour
{
    //movement variables
    public float movePower = 2f;
    public float moveAccel = 1f;

    float defaultMovePower;
    float defaultMoveAccel;
    
    public float maxJumpHeight = 10f;
    public float jumpPower = 10f;

    public Health health;
    public Animator animator;
    public Rigidbody playerRigid;

    public StateMachine stateMachine;

    private GameObject myObject;

    public int facing = 1;

    public int combo = 0;
    public int highestCombo = 0;

    public bool canDoubleJump = true;
    private float maxHealth;
    [SerializeField] FloatingHealthBar healthBar;
    [SerializeField] TextMeshProUGUI comboText = null;
    [SerializeField] TextMeshProUGUI healthText = null;

    public SpriteRenderer sprite;

    [SerializeField] GameObject invincibleParticles;
    [SerializeField] GameObject washedParticles;

    [SerializeField] PhysicsMaterial slippery;
    [SerializeField] Collider collider;


    public int puddleTimer = 0;

    public int washedTimer = 0;

    //A bool used for cancelling attacks in combos early. Set/unset by the animator, and checked/unset by the player's state.
    public bool cancelCheck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myObject = this.gameObject;
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        //Debug.Log("welcome to my awesome player start");
        playerRigid = GetComponentInChildren<Rigidbody>();
        invincibleParticles = transform.Find("InvincibleParticles").gameObject;

        if(playerRigid == null)
        {
            Debug.LogError("Failed to find the player's rigid body component!");
        }
        stateMachine = GetComponent<StateMachine>();
        if (stateMachine != null)
        {
            stateMachine.StateInit(new PlayerIdle());
        }

        if(comboText == null)
        {
            Debug.LogError("ComboText is null!");
        }

        defaultMovePower = movePower;
        defaultMoveAccel = moveAccel;

        maxHealth = health.health;
        healthBar = GameObject.FindWithTag("HUD").GetComponentInChildren<FloatingHealthBar>();
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            //Debug.Log("IT JUMPS IN THE NORMAL PLAYER WORLD");
        }
        if (healthBar != null) healthBar.UpdateHealthBar(health.health, maxHealth);

    }

    private void FixedUpdate()
    {
        if (puddleTimer > 0)
        {
            HandlePuddle();
        }
        if (washedTimer > 0)
        {
            HandleWashed();
        }
    }

    private void HandlePuddle()
    {
        puddleTimer--;
        if (puddleTimer % 60 == 0 && health.health > 1)
        {
            health.LoseHealth(1f);
            UpdateUI();
        }
        if (puddleTimer == 0)
        {
            sprite.color = Color.white;
            moveAccel = defaultMoveAccel;
            movePower = defaultMovePower;
        }
    }

    private void HandleWashed()
    {
        washedTimer--;
        if (washedTimer == 0)
        {
            sprite.color = Color.white;
            moveAccel = defaultMoveAccel;
            movePower = defaultMovePower;
            collider.material = null;
            washedParticles.SetActive(false);
        }
    }

    public void Die()
    {
        GameManager.instance.SaveResults(GetHP(), GetCombo(), FindFirstObjectByType<UI_Script>().GetTime());
        //Debug.Log("PLAYER SCRIPT! i have died");
        SceneManager.LoadScene("LoseScene");
        MusicManager.PauseBackgroundMusic();

    }

    public bool IsGrounded()
    {
        Collider col = transform.GetComponentInChildren<Collider>();
        Ray ray = new Ray(col.bounds.center,Vector3.down);
        float radius = col.bounds.extents.x - 0.05f;
    
        float fullDistance = col.bounds.extents.y + 0.05f;
        return Physics.SphereCast(ray,radius,fullDistance);
    }

    //default movement behavior, only run when called by the current state
    public void DefaultMove()
    {
        Vector3 newVelocity = playerRigid.linearVelocity;

        
        if (Input.GetAxisRaw("Horizontal") != 0)
        {
            if (Mathf.Abs(newVelocity.x + (Input.GetAxisRaw("Horizontal") * moveAccel)) >= movePower)
            {
                newVelocity.x = Input.GetAxisRaw("Horizontal") * movePower;
            }
            else
            {
                newVelocity.x += Input.GetAxisRaw("Horizontal") * moveAccel;
            }
            
        }
        playerRigid.linearVelocity = newVelocity;
    }

    public bool JumpCheck()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (IsGrounded() == true)
                {
                    SoundEffectManager.Play("Jump");
                    return true;

                }
                else if (canDoubleJump)
                {
                    canDoubleJump = false;
                    SoundEffectManager.Play("Jump");
                    return true;
                }
            return false;
                
        }
        else return false;
    }

    //-1 for face left,
    public void Face(bool faceRight)
    {
        if (faceRight == true)
        {
            facing = 1;
            
        }
        else
        {

            facing = -1;
        }
        myObject.transform.localScale = new Vector3(facing, myObject.transform.localScale.y, 1);
    }

    public void UpdateCombo(int amount)
    {
        combo = amount;
        if(combo > highestCombo)
        {
            highestCombo = combo;
        }
        UpdateUI();
    }
    public int GetCombo()
    {
        return highestCombo;
    }

    public void UpdateUI()
    {
        comboText.text = combo.ToString();
        healthText.text = Mathf.CeilToInt(health.health).ToString();
    }

    public void GainHealth(float amount)
    {
        health.GainHealth(amount);
        SoundEffectManager.Play("GainHealth");
        UpdateUI();
    }

    //Default behavior for landing, such as resetting air action variables. -Ethelyn
    public void Land()
    {
        canDoubleJump = true;
    }
    public float GetHP()
    {
        return health.GetHealth();
    }

    public void GoInvincible(int time)
    {
        health.invincible = time;
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.5f);
        invincibleParticles.SetActive(true);
        
        SoundEffectManager.Play("GoInvincible");
    }
    public void GoVincible()
    {
        health.invincible = 0;   
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1f);
        invincibleParticles.SetActive(false);
        SoundEffectManager.Play("GoVincible");
    }

    public void GoPuddled()
    {
        puddleTimer = 300;
        sprite.color = Color.sandyBrown;
        moveAccel = 0.5f*defaultMoveAccel;
        movePower = 0.5f*defaultMovePower;
        washedParticles.SetActive(false);
        SoundEffectManager.Play("Puddle");
    }

    public void GoWashed(GameObject washer)
    {
        PlayerWashed washedState = new PlayerWashed();
        transform.localScale = new Vector3(1, 1, 1);
        washedState.washer = washer;
        stateMachine.ChangeState(washedState);
        collider.material = slippery;
        washedParticles.SetActive(true);
        moveAccel = 0.3f*defaultMoveAccel;
        movePower = 2f*defaultMovePower;
        SoundEffectManager.Play("Washer");
    }
}
