using UnityEngine;

public class ProjectileEnemy : MonoBehaviour
{
    public Vector2 speed = Vector2.zero;
    public Vector2 shotSpot = Vector2.zero;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        transform.position = Vector3.MoveTowards(transform.position, shotSpot, speed.x * Time.deltaTime);   
        //Debug.Log("Speed: " + speed.ToString());
        
    }

    public void setSpeed(Vector2 inSpeed)
    {
        speed = inSpeed;
    }

    public void setShotSpot(Vector2 spot)
    {
        shotSpot = spot;
    }
}
