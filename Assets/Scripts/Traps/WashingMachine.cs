using UnityEngine;

public class WashingMachine : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("ThePlayer"))
        {
            Player player = other.transform.parent.GetComponent<Player>();
            if (player != null)
            {
                player.GoWashed(gameObject);
            }
            //Destroy(gameObject);
        }
    }
}
