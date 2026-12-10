using UnityEngine;
using UnityEngine.UI;

public class Melee_Move : MonoBehaviour
{

    public Vector3 acceleration, velocity, position;
    public float maxSpeed = 5, rotateSpeed = 5;
    public float maxForce = 4, preferredRange = 5;
    public Transform player;
    public float radius = 50;
    public LayerMask LayerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        position = transform.position;

    }
    Vector3 desired, steering, direction;

    // Update is called once per frame
    void FixedUpdate()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, LayerMask);
        if (hits.Length > 0)
        {

            player = hits[0].GetComponent<Playermovement>().transform;

        }
        if (player != null) {
            if ((transform.position - player.transform.position).magnitude > preferredRange)
            {

                direction = (player.transform.position - transform.position).normalized;

                desired = (player.position - transform.position).normalized * maxSpeed;
                steering = Vector3.ClampMagnitude(desired - velocity, maxForce); // desired - velocity = steering BUT if this would be bigger than maxForce, set to maxForce
                acceleration = steering;

                velocity = velocity + acceleration * Time.deltaTime;
                position = position + velocity * Time.deltaTime;
                transform.position = position;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotateSpeed * Time.deltaTime);
            }
            else
            {
                direction = (player.transform.position - transform.position).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotateSpeed * Time.deltaTime);

            }
        }
        
    }
}
