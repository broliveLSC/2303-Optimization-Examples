using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    float remainingTime = 0;
    BulletPool pool;

    private void OnEnable()
    {
        remainingTime = 3;
    }

    private void OnDisable()
    {
        if (pool != null)
        {
            pool.AddToQueue(this);
        }
    }

    public void SetPool(BulletPool bp)
    {
        pool = bp;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(transform.forward * 10 * Time.deltaTime);

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
            gameObject.SetActive(false);
    }
}
