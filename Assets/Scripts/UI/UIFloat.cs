using UnityEngine;
public class UIFloat : MonoBehaviour
{
    public float speed = 2f;
    public float height = 5f;
    public float width = 5f;

    private Vector3 startPosition;
    private void Start()
    {
        startPosition = transform.position;
    }
    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;
        float newX = startPosition.x + Mathf.Sin(Time.time * speed) * width;

        transform.position = new Vector3(newX, newY, 0);
    }
}