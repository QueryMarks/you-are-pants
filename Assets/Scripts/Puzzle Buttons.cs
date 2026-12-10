using System;
using UnityEngine;

public class PuzzleButtons : MonoBehaviour
{
    [SerializeField] Vector2 rightSpot;

    [SerializeField] Vector3 respawnSpot = new Vector3(0,0,-1); //z = -1 means the button has no respawn spot! - Used because I cannot set Vector2 t NULL!

    [SerializeField] public float maxVelocity = 3f;
    [SerializeField] public float maxVelocityPlayer = 6f;
    [SerializeField] public float slowDownVelocity = 0.6f;
    [SerializeField] public float playerSpeedUpVelocity = 1.2f;
    
    Collider col;
    bool state = false;     //Whether or not this puzzle box is standing in the correct state!

    Rigidbody rb;

    private bool playerRiding = false;

    private GameObject thePlayer = null;

    private Rigidbody rgp = null;

    private Vector3 previousVelocity = Vector3.zero;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col = gameObject.GetComponent<Collider>();

        if(col == null)
        {
            Debug.LogError("Failed to get Puzzle Cube's collider!");
        }

        rb = GetComponent<Rigidbody>();

        if(rb == null)
        {
            Debug.LogError("Failed to get Puzzle Button's Rigid Body!");
        }

        if(thePlayer == null)
        {
            thePlayer = GameObject.FindGameObjectsWithTag("ThePlayer")[1]; //[0] is the body, not the Empty Game Object - ME

            if(thePlayer == null)
            {
                Debug.LogError("Failed to find the player in a Puzzle Button!");
            }

            rgp = thePlayer.GetComponent<Rigidbody>();

            if(rgp == null)
            {
                Debug.LogError("Failed to find the player's rigid body!");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //If the box I am assigned to is ontop of me
        //Change my state to true! - meaning the the thing is complete!

        //Debug.Log(transform.position.ToString() + "\n" + rightSpot.ToString());

        if(respawnSpot.z != -1)
        {
            if(transform.position.x >= rightSpot.x && transform.position.x <= rightSpot.x + 1)
            {
                //Debug.Log("Corret X");
                //I am within the right spot on the X!
                if(transform.position.y >= rightSpot.y && transform.position.y <= rightSpot.y + 1)
                {
                    //Debug.Log("Correct Y");
                    //I am within the right spot on both X and Y!
                    state = true;
                    //Debug.Log("I am in the right spot!");
                    //Debug.Log(transform.position.ToString());
                }
                else
                {
                    state = false;
                }

            }
            else
            {
                state = false;
            }
        }

        //Debug.Log("");
        
    }

    public void FixedUpdate()
    {
        float newX;

        if(playerRiding == true)
        {
            //Debug.Log("Max: " + maxVelocityPlayer);
            if(rb.linearVelocity.x >= maxVelocityPlayer)
            {
                //Debug.Log("Slowing on the right!");
                newX = rb.linearVelocity.x - slowDownVelocity;
                rb.linearVelocity = new Vector3(newX,rb.linearVelocity.y,rb.linearVelocity.z);
            
            }
            else if(rb.linearVelocity.x  <= -1 * maxVelocityPlayer)
            {
                //Debug.Log("Slowing on the left!");
                newX = rb.linearVelocity.x + slowDownVelocity;
                rb.linearVelocity = new Vector3(newX,rb.linearVelocity.y,rb.linearVelocity.z);
            }

           
            
        }
        else
        {
            if(rb.linearVelocity.x >= maxVelocity)
            {
                //Debug.Log("Slowing on the right!");
                newX = rb.linearVelocity.x - slowDownVelocity;
                rb.linearVelocity = new Vector3(newX,rb.linearVelocity.y,rb.linearVelocity.z);
            
            }
            else if(rb.linearVelocity.x  <= -1 * maxVelocity)
            {
                //Debug.Log("Slowing on the left!");
                newX = rb.linearVelocity.x + slowDownVelocity;
                rb.linearVelocity = new Vector3(newX,rb.linearVelocity.y,rb.linearVelocity.z);
            }
            else
            {
                rb.linearVelocity = Vector3.zero;
            }
        }


    }

    public bool GetButtonState()
    {
        return state;
    }

    public void OnCollisionEnter(Collision collision)
    {
       
        //Debug.Log("TOUCHING!");

        if(collision.gameObject.tag.Equals("Wall"))
        {
            //Debug.Log("Respawn: " + respawnSpot.z);
            if(respawnSpot.z == -1)
            {
                if(transform.position.x > collision.transform.position.x)
                {
                    transform.position = new Vector3(transform.position.x + 1,transform.position.y ,0);
                }
                else
                {
                    transform.position = new Vector3(transform.position.x - 1,transform.position.y  ,0);
                }
            }
            else
            {
                //Debug.Log("ASDASD");
                rb.linearVelocity = Vector3.zero;
                transform.position = respawnSpot;
            }


        }
        else if(collision.gameObject.tag.Equals("ThePlayer"))
        {
            playerRiding = true;
        }
        else 
        {

        }
    }

    public void OnCollisionStay(Collision collision)
    {
        float newX;

        if(collision.gameObject.tag.Equals("ThePlayer"))
        {
            playerRiding = true;
            //Do stuff here to check where the player is and apply a speed up based on the edge of the box

            if(collision.transform.position.x >= col.bounds.center.x + 0.5f)
            {
                //Debug.Log("Speeding up right!");
                newX = rb.linearVelocity.x + playerSpeedUpVelocity;
                previousVelocity = rb.linearVelocity;
                rb.linearVelocity = new Vector3(newX,rb.linearVelocity.y,rb.linearVelocity.z);
            }
            else if (collision.transform.position.x <= col.bounds.center.x - 0.5f)
            {
                //Debug.Log("Speedin up left!");
                newX = rb.linearVelocity.x - playerSpeedUpVelocity;
                previousVelocity = rb.linearVelocity;
                rb.linearVelocity = new Vector3(newX,rb.linearVelocity.y,rb.linearVelocity.z);
            }
            else
            {
                //Player is standing in the dead center, let the cart move on its own - ME
                //Debug.Log(previousVelocity);
                rb.linearVelocity = previousVelocity;
            }
            //Debug.Log("Velocity: " + rb.linearVelocity);

            
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag.Equals("ThePlayer"))
        {
            playerRiding = false;   
        }
    }

    public void ResetPosition()
    {
        transform.position = respawnSpot;
        rb.linearVelocity = Vector3.zero;
    }
}
