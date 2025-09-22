using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerE5 : MonoBehaviour
{
    Animator anim;
    
    int id_dodge = Animator.StringToHash("dodge");

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>(); 
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat("speed", Mathf.Abs(Input.GetAxis("Horizontal")));

        if(Input.GetButtonDown("Jump"))
        {
            anim.SetTrigger("jump");
        }

        if(Input.GetButtonDown("Fire1"))
        {
            anim.SetTrigger(id_dodge);
        }
    }
}
