using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerActions : MonoBehaviour
{
    private Animator anim;
    public GameObject hitbox;
    private bool moving = false;
    private bool lighta = false, super = false;
    private bool heavy = false;
    private bool timerToggle = false;
    private float Timer = 0;
    public float endLag = 0;
    public float moveSpeed = 5;
    public Vector2 movement;
    public static PlayerActions PA;
    public float SuperMeter = 0, hp = 100, maxHp = 100;
    public int superAttack = 0;
    public LayerMask mask;


    Rigidbody rb;
    InputAction moveAction, jumpAction, lightAtk, heavyAtk, superAtk, dashAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        lightAtk = InputSystem.actions.FindAction("Light Attack");
        heavyAtk = InputSystem.actions.FindAction("Heavy Attack");
        superAtk = InputSystem.actions.FindAction("Super Move");
        dashAction = InputSystem.actions.FindAction("Dodge");

        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        movement = moveAction.ReadValue<Vector2>();
        if (lightAtk.triggered)
        {
            lighta = true;
            endLag = .1f;
        }
        if (heavyAtk.triggered)
        {
            heavy = true;
            endLag = 0.2f;
        }
        if (superAtk.triggered) {
            super = true;
        }
        if(dashAction.triggered) { 
        
        }
    }
    private void FixedUpdate()
    {
        if (timerToggle)
        {
            Timer += Time.deltaTime;
            anim.SetFloat("EndLag", Timer);
            if(Timer > endLag)
            {
                unFreezeAnimation();
                timerToggle = false;
            }
        }
        Vector3 forComponent = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized * movement.y;
        Vector3 horComponent = Camera.main.transform.right * movement.x;
        Vector3 moveVec = (forComponent + horComponent).normalized * moveSpeed * Time.deltaTime;

        rb.MovePosition(moveVec + transform.position);

        if (moveVec.sqrMagnitude != 0)
        {
            moving = true;
        }else
        {
            moving = false;
        }

        anim.SetBool("moving", moving);
        if (lighta) { 
            anim.SetTrigger("Light attack");
            endLag = 10;
            lighta = false;
            heavy = false;
        }
        
        if (heavy) { 
            anim.SetTrigger("Heavy attack");
            endLag = 10;
            heavy = false;
        }
        
        if (super)
        {
            //if (SuperMeter > 100)
            //{
                //SuperMeter -= 100;
                //anim.SetTrigger("Super Duper Super");
            //}
            if (SuperMeter > 35)
            {
                SuperMeter -= 35;
                anim.SetTrigger("Duper Super");
                
            }
            else if (SuperMeter > 50)
            {
                //SuperMeter -= 50;
                //anim.SetTrigger("Super");
            }
            super = false;
        }
        
    }

    void freezeAnimation()
    {
        //anim.speed = 0;
        timerToggle = true;
        Timer = 0;
    }

    void unFreezeAnimation()
    {
        anim.speed = 1;
        Timer = 0;
    }

    void activate_hitbox()
    {
        hitbox.SetActive(true);
    }
    void deactivate_hitbox()
    {
        if (hitbox.activeInHierarchy)
        {
            hitbox.SetActive (false);
        }
    }
    void StopTime()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 50, mask);

        if (hits.Length > 0)
        {
            
            hits[0].GetComponent<Melee_Move>().freeze = true;
            hits[0].GetComponent<Brocboi_ai>().freeze = true;
   
        }
    }
    void ResumeTime()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 50, mask);

        if (hits.Length > 0)
        {

            hits[0].GetComponent<Melee_Move>().freeze = false;
            hits[0].GetComponent<Brocboi_ai>().freeze = false;

        }
    }
}
