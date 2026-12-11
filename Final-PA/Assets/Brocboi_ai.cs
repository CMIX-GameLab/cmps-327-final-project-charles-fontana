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
    public Transform player;
    public bool hurt = false, freeze = false, test = false;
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
        print("real");
        if (HealthScript.HS.death) { gameObject.SetActive(false); }

        Collider[] hit = Physics.OverlapSphere(transform.position, radius, LayerMask);
        if (hit.Length > 0)
        {
            test = true;
            player = hit[0].GetComponent<Playermovement>().transform;

        }

        if (!hurt)
        {
            if (player != null)
            {
                test = true;
                print("player found");
                if ((transform.position - player.transform.position).magnitude > preferredRange)
                {
                    print("move should be true");
                    
                    anima.SetBool("Moving", true);

                    direction = (player.transform.position - transform.position).normalized;

                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up)), rotateSpeed * Time.deltaTime);
                }
                else
                {
                    print("move should be false");
                    anima.SetBool("Moving", false);

                    direction = (player.transform.position - transform.position).normalized;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up)), rotateSpeed * Time.deltaTime);

                }
                if ((transform.position - player.transform.position).magnitude <= preferredRange)
                {
                    timeTillAtk -= Time.deltaTime;
                }
                if (timeTillAtk <= 0 && !freeze)
                {
                    anima.SetTrigger("Atk");
                    timeTillAtk = atkSpeed;
                }
            }
            else
            {
                //player = Playermovement.PM.transform;
                print("no player for broc_AI");
            }
            
        }
        
    }
}
