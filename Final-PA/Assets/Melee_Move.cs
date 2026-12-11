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
    Rigidbody rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        position = transform.position;
        rb = GetComponent<Rigidbody>();

    }
    Vector3 desired, steering, direction;

    // Update is called once per frame
    void ApplyRules()
    {
        GameObject[] gos;
        gos = Spawner.SP.allenemy;

        Vector3 centerVec = Vector3.zero;
        Vector3 avoidVec = Vector3.zero;
        float groupSpeed = .01f;
        float neighorDist;
        int groupSize = 0;
        foreach (GameObject go in gos)
        {
            if (go != this.gameObject)
            {
                neighorDist = Vector3.Distance(go.transform.position, this.transform.position);
                

                if (neighorDist < avoiddist) { avoidVec += (this.transform.position - go.transform.position); }

                
            }
        }
    }
    void FixedUpdate()
    {
        //ApplyRules();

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
                //transform.position = position;

                rb.MovePosition(position + transform.position);

                //direction = new Vector3(direction.x, 0, direction.z);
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
