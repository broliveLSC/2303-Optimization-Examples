using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerE4Polling : MonoBehaviour
{
    [SerializeField] float walkSpeed;
    [SerializeField] float jumpForce;

    Transform cam;
    CharacterController controller;

    Vector3 horizontalForce;
    Vector3 verticalForce;

    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main.transform;
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if(Input.GetButtonDown("Jump"))
        {
            verticalForce = Vector3.up * jumpForce;
        }

        var inputDir = CameraRelativeInput(new Vector2(h, v));
        horizontalForce = inputDir * walkSpeed;

        controller.Move((horizontalForce + verticalForce) * Time.deltaTime);

        verticalForce.y -= Time.deltaTime * 9.8f;

        if (verticalForce.y < 0 && controller.isGrounded)
            verticalForce.y = 0;
    }

    Vector3 CameraRelativeInput(Vector2 input)
    {
        var forward = cam.forward * input.y;
        var right = cam.right * input.x;
        var result = forward + right;
        result.Normalize();
        result.y = 0;

        return result;
    }
}
