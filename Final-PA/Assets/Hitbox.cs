using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public LayerMask mask;
    public float radius = 1f;
    public float dmg = 1f;
    public PlayerActions player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, mask);

        if(hits.Length > 0)
        {

            hits[0].GetComponent<HealthScript>().ApplyDamage(dmg);
            
            player.SuperMeter += dmg;
            
            gameObject.SetActive(false);

            
        }
        else
        {
            gameObject.SetActive(true);
        }
    }
}
