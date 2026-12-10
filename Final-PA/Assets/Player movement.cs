using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class Playermovement : MonoBehaviour
{
    public static Playermovement PM;

    public float endLag = 0;
    public float moveSpeed = 5;
    public Vector2 movement;
    public Vector2 mouseInput, camRot;


    Rigidbody rb;
    InputAction moveAction, lookAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");

    }
    void Update()
    {
        movement = moveAction.ReadValue<Vector2>();

        mouseInput = lookAction.ReadValue<Vector2>();
        camRot.x += mouseInput.x / 10;
        camRot.y -= mouseInput.y / 10;
        camRot.y = Mathf.Clamp(camRot.y, -20, 70);
    }
    // Update is called once per frame
    private void FixedUpdate()
    {
        Vector3 forComponent = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized * movement.y;
        Vector3 horComponent = Camera.main.transform.right * movement.x;
        Vector3 moveVec = (forComponent + horComponent).normalized * moveSpeed * Time.deltaTime;

        rb.MovePosition(moveVec + transform.position);

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveVec), moveSpeed * Time.deltaTime);
        

        //rb.MoveRotation(Quaternion.Euler(0, moveVec.x +moveVec.z + transform.rotation.y, 0));

    }
}
