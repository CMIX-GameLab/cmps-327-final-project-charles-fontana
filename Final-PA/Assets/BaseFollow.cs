using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class BaseFollow : MonoBehaviour
{
    public Transform target;
    public Vector2 mouseInput, camRot;
    InputAction lookAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");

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
        transform.position = target.position;
        transform.rotation = (Quaternion.Euler(0, camRot.x, 0));

    }
}
