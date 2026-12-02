using UnityEngine;
using System.Collections;
public class BossController : MonoBehaviour
{
    public Sprite hitSprite;
    public float hitDuration = 0.2f;
    public int hitScore = 100;

    public int healt = 50;
    public int killScore = 10000;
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

            healt -= 1;

            ScoreManager.instance.AddScore(hitScore);

            if (healt <= 0)
            {
                ScoreManager.instance.AddScore(killScore);
                Destroy(gameObject);
                return;
            }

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

