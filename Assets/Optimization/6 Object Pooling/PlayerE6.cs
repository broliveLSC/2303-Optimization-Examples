using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerE6 : MonoBehaviour
{
    [SerializeField] float walkSpeed;

    Transform cam;
    CharacterController controller;

    Vector3 horizontalForce;

    [SerializeField] GameObject bulletPrefab;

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

        if (Input.GetButtonDown("Jump"))
        {
            FireUnoptimized();
        }

        var inputDir = CameraRelativeInput(new Vector2(h, v));
        horizontalForce = inputDir * walkSpeed;

        controller.Move((horizontalForce) * Time.deltaTime);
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

    void FireUnoptimized()
    {
        Destroy(Instantiate(bulletPrefab, transform.position, Quaternion.identity), 3);
    }
}
