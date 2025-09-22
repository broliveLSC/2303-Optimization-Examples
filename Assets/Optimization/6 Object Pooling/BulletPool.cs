using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] int bulletAmount;

    Queue<Bullet> remainingBullets = new Queue<Bullet>();

    // Start is called before the first frame update
    void Start()
    {
        for(int i = 0; i < bulletAmount; i++)
        {
            var b = Instantiate(bulletPrefab);
            b.SetPool(this);
            b.gameObject.SetActive(false);
        }
    }

    public void SpawnBulletAtLocation(Vector3 location)
    {
        if(remainingBullets.Count > 0)
        {
            var current = remainingBullets.Dequeue();

            current.gameObject.SetActive(true);

            current.transform.position = location;
        }
    }

    public void AddToQueue(Bullet b)
    {
        remainingBullets.Enqueue(b);
    }
}
