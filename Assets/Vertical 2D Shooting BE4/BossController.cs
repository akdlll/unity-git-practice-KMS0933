using UnityEngine;

public class BossController : MonoBehaviour
{
    public Sprite hitSprite;

    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            spriteRenderer.sprite = hitSprite;
            Destroy(other.gameObject);
        }
    }
}

    // // Update is called once per frame
    // void Update()
    // {
        
    // }

