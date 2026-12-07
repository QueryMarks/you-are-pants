using System;
using UnityEngine;

public class SkyboxRotation : MonoBehaviour
{
    public float speed = 1;
    private GameObject player = null;
    private Vector3 lastPlayerPos = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(player == null)
        {
            player = GameObject.FindGameObjectsWithTag("ThePlayer")[0];

            if(player == null)
            {
                Debug.LogError("Failed to find the player!");
            }

            lastPlayerPos = player.transform.position;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(lastPlayerPos.x != player.transform.position.x)
        {
            if(lastPlayerPos.x > player.transform.position.x)
            {
                //The player moved right
                RenderSettings.skybox.SetFloat("_Rotation", RenderSettings.skybox.GetFloat("_Rotation") + speed * Time.deltaTime);

            }
            else
            {
                //The player moved left
                RenderSettings.skybox.SetFloat("_Rotation", RenderSettings.skybox.GetFloat("_Rotation") + (-1*speed) * Time.deltaTime);
            }

            lastPlayerPos = player.transform.position;
        }
        else
        {
            //Do nothing, the player has not moved!
        }
    }
}
