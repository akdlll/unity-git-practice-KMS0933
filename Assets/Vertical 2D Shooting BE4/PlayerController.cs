using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 10f; //public 공룡(공용)
    public GameObject bulletPrefab;
    public float bulletSpeed = 200f;
    // int[] scores = new int[5];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        // for (int i = 0; i < scores.Length; i++)
        //     scores[i] = (i + 1) * 10;

        // Debug.Log(scores[0]);
        // Debug.Log(scores[1]);
        // Debug.Log(scores[2]);
        // Debug.Log(scores[3]);
        // Debug.Log(scores[4]);
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        
        Vector3 direction = new Vector3(x, y, 0);
        transform.position += direction.normalized * speed * Time.deltaTime;
        
        if(Input.GetKeyDown(KeyCode.Z))
        {
            for(int i = 0; i < 3; i++)
            {
                GameObject bullet = Instantiate(bulletPrefab);
                Vector3 bulletPos = transform.position;
                bulletPos.y += 0.3f *i;
                bullet.transform.position = bulletPos;
                bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up*bulletSpeed);
                
                Destroy(bullet, 0.8f);
            }
            // {
            // GameObject bullet1 = Instantiate(bulletPrefab);
            // bullet1.transform.position = transform.position;
            // bullet1.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bulletSpeed);
            
            // GameObject bullet2 = Instantiate(bulletPrefab);
            // bullet2.transform.position = transform.position;
            // bullet2.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bulletSpeed);
            
            // GameObject bullet3 = Instantiate(bulletPrefab);
            // bullet3.transform.position = transform.position;
            // bullet3.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bulletSpeed);
            // Destroy(bullet, 0.8f);
            // }
        }   
    }
}

