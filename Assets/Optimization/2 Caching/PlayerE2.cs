using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerE2 : MonoBehaviour
{
    [SerializeField] float walkSpeed;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        var inputDir = CameraRelativeInput(new Vector2(h, v));

        GetComponent<CharacterController>().Move(inputDir * Time.deltaTime * walkSpeed);
    }

    Vector3 CameraRelativeInput(Vector2 input)
    {
        var forward = Camera.main.transform.forward * input.y;
        var right = Camera.main.transform.right * input.x;
        var result = forward + right;
        result.Normalize();
        result.y = 0;

        return result;
    }
}
