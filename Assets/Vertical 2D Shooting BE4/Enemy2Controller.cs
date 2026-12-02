using UnityEngine;
using System.Collections;


public class Enemy2Controller : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public float minX = -2.0f;
    public float maxX = 2.0f;

    public Sprite hitSprite;
    public float hitDuration = 0.2f;
    public int hitScore = 10;

    public int healt = 5;
    public int killScore = 300;


    private int direction = 1;

    private SpriteRenderer spriteRenderer;
    private Sprite originalSprite;
    private Coroutine hitCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSprite = spriteRenderer.sprite;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        if (transform.position.x >= maxX)
        {
            direction = -1;
        }
        else if (transform.position.x <= minX)
        {
            direction = 1;
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            Destroy(other.gameObject);

            ScoreManager.instance.AddScore(hitScore);

            if (hitCoroutine != null)
            {
                StopCoroutine(hitCoroutine);
            }

            hitCoroutine = StartCoroutine(HitEffect());
        }
    }

    IEnumerator HitEffect()
    {
        spriteRenderer.sprite = hitSprite;

        yield return new WaitForSeconds(hitDuration);

        spriteRenderer.sprite = originalSprite;
        hitCoroutine = null;
    }
}
