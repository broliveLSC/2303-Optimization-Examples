using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerE4Event : MonoBehaviour
{
    [SerializeField] float walkSpeed;
    [SerializeField] float jumpForce;

    Transform cam;
    CharacterController controller;

    Vector3 horizontalForce;
    Vector3 verticalForce;

    IA_Example4 input;

    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main.transform;
        controller = GetComponent<CharacterController>();
        input = new IA_Example4();
        input.Enable();

        input.Example.Jump.performed += ctx => Jump();

        input.Example.Move.performed += ctx =>
        {
            var rawInput = input.Example.Move.ReadValue<Vector2>();
            var inputDir = CameraRelativeInput(rawInput);
            horizontalForce = inputDir * walkSpeed;
        };

        input.Example.Move.canceled += ctx => { horizontalForce = Vector3.zero; };
    }

    // Update is called once per frame
    void Update()
    {
        // still polling

        /*
        float h = input.Example.Move.ReadValue<Vector2>().x;
        float v = input.Example.Move.ReadValue<Vector2>().y;

        var inputDir = CameraRelativeInput(new Vector2(h, v));
        horizontalForce = inputDir * walkSpeed;*/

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

    void Jump()
    {
        verticalForce = Vector3.up * jumpForce;
    }

    void StopMoving()
    {
        horizontalForce = Vector3.zero;
    }
}

