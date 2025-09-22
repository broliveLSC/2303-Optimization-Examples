using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyE3 : MonoBehaviour
{
    GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        player = FindObjectOfType<PlayerE1>().gameObject;

        //player = GameObject.Find("Jeff");
    }
}
