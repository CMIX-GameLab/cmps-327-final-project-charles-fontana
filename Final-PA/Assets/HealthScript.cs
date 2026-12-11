using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public static HealthScript HS;
    public float health = 50f;
    public float stagger = 0;
    public float hitStun = 0;
    public float breakpoint = 8;
    private Animator anim;
    public PlayerActions player;


    public void Start()
    {
        anim = GetComponent<Animator>();
        player.hp = health;
    }

    public void FixedUpdate()
    {
        if (stagger >= 0) {
            anim.SetFloat("Hitstun", stagger);
            stagger -= Time.deltaTime;
        }
        else
        {
            hitStun = 0;
        }
    }
    public void ApplyDamage(float damage)
    {
        health -= damage;
        if(stagger < breakpoint)
        {
            stagger += damage;
        }

        if (stagger > breakpoint && hitStun == 0)
        {
            anim.SetTrigger("BreakPoint");
            stagger -= breakpoint/2;
            hitStun += damage;
        }
        if (health < 0)
        {
            anim.SetTrigger("Dead");
            if (stagger == 0) { gameObject.SetActive(false); } 

        }
        player.hp = health;
    }
}
