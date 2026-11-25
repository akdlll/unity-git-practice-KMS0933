using UnityEngine;
using System.Collections;
public class BossController : MonoBehaviour
{
    public Sprite hitSprite;
    public float hitDuration = 0.2f;
    public int hitScore = 100;

    private SpriteRenderer spriteRenderer;
    private Sprite originalSprite;
    private Coroutine hitCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSprite = spriteRenderer.sprite;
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

    // // Update is called once per frame
    // void Update()
    // {
        
    // }

