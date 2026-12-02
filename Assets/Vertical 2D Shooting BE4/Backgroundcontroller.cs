using UnityEngine;

public class Backgroundcontroller : MonoBehaviour
{
    public float scrollSpeed = 2.0f;
    public float resetY = -10.0f;
    public float repeatDistance = 20.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * scrollSpeed * Time.deltaTime;

        if (transform.position.y <= resetY)
        {
            transform.position += Vector3.up * repeatDistance;
        }
    }
}
