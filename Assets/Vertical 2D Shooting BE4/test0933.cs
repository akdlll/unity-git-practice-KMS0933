using UnityEngine;

public class test0933 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // int j = 1;
        // while (true)
        // {
        //     if (j > 5)
        //     {
        //         break;
        //     }
        //     Debug.Log(j);
        //     j++;
        // }
        int k = 1;
        while (k <= 10)
        {
            if (k % 2 == 0)
            {
                k ++;
                continue;
            }
            Debug.Log(k);
            k++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

