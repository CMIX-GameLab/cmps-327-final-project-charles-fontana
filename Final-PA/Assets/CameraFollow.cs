using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float lerFactor = 1.0f;
    public Vector2 mouseInput, camRot;
    InputAction lookAction;
    public Vector3 offsetter = new Vector3(0, 3, -5);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        mouseInput = lookAction.ReadValue<Vector2>();
        camRot.x += mouseInput.x / 10;
        camRot.y -= mouseInput.y / 10;
        camRot.y = Mathf.Clamp(camRot.y, -20, 70);
    }
    void FixedUpdate()
    {
        transform.rotation = (Quaternion.Euler(camRot.y, camRot.x, 0));
        //transform.position = Vector3.Lerp(transform.position + offsetter, target.position + offsetter, lerFactor);
    }
}
