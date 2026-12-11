using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class Melee_Move : MonoBehaviour
{

    public Vector3 acceleration, velocity, position;
    public float maxSpeed = 5, rotateSpeed = 5;
    public float maxForce = 4, preferredRange = 5;
    public Transform player;
    public float radius = 50;
    public LayerMask LayerMask;
    public float avoiddist = 3;
    public bool freeze = false, dead = false;
    public float distance = 0;
    public Make_Ui ui;
    Rigidbody rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        position = transform.position;
        rb = GetComponent<Rigidbody>();

    }
    Vector3 desired, steering, direction;

    // Update is called once per frame
    void FixedUpdate()
    {
        
        if (dead) { ui.Win_con += 1; gameObject.SetActive(false); return; }
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, LayerMask);
        if (hits.Length > 0)
        {

            player = hits[0].GetComponent<Playermovement>().transform;

        }

        if (player != null || !freeze) {
            distance = (transform.position - player.transform.position).magnitude;
            if ((transform.position - player.transform.position).magnitude > preferredRange)
            {

                direction = (player.transform.position - transform.position).normalized;
                /*
                desired = (player.position - transform.position).normalized * maxSpeed;
                steering = Vector3.ClampMagnitude(desired - velocity, maxForce); // desired - velocity = steering BUT if this would be bigger than maxForce, set to maxForce
                acceleration = steering;

                velocity = velocity + acceleration * Time.deltaTime;
                position = position + velocity * Time.deltaTime;
                transform.position = position;*/

                Vector3 forComponent = Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up).normalized * maxSpeed;
                //Vector3 horComponent = Camera.main.transform.right * movement.x;
                Vector3 moveVec = (forComponent).normalized * maxForce * Time.deltaTime;
                rb.MovePosition(moveVec + transform.position);

                //direction = new Vector3(direction.x, 0, direction.z);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up)), rotateSpeed * Time.deltaTime);
            }
            else
            {
                direction = (player.transform.position - transform.position).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up)), rotateSpeed * Time.deltaTime);

            }
        }
        
    }
}
