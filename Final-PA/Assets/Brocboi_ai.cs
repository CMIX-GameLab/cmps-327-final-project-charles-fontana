using UnityEngine;

public class Brocboi_ai : MonoBehaviour
{
    public static Brocboi_ai BROC;
    private Animator anima;

    public Vector3 acceleration, velocity, position;
    public float maxSpeed = 5, rotateSpeed = 5;
    public float maxForce = 4, preferredRange = 5;
    public float atkSpeed = 2f, speed_of_attack = 8f;
    float timeTillAtk = 3.0f;
    public Transform player = Playermovement.PM.transform;
    public bool hurt = false;
    public float radius = 50;
    public LayerMask LayerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        position = transform.position;
        anima = GetComponent<Animator>();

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
        if (!hurt)
        {
            if (player != null)
            {
                if ((transform.position - player.transform.position).magnitude > preferredRange)
                {
                    anima.SetBool("Moving", true);

                    direction = (player.transform.position - transform.position).normalized;

                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotateSpeed * Time.deltaTime);
                }
                else
                {
                    anima.SetBool("Moving", false);

                    direction = (player.transform.position - transform.position).normalized;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotateSpeed * Time.deltaTime);

                }
                if ((transform.position - player.transform.position).magnitude <= preferredRange)
                {
                    timeTillAtk -= Time.deltaTime;
                }
                if (timeTillAtk <= 0)
                {
                    anima.SetTrigger("Atk");
                    timeTillAtk = atkSpeed;
                }
            }
            else
            {
                //player = Playermovement.PM.transform;

            }
            
        }
        
    }
}
