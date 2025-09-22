using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerE7 : MonoBehaviour
{
    [SerializeField] IntData maxHp;
    int currentHp;

    // Start is called before the first frame update
    void Start()
    {
        currentHp = maxHp.value;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
