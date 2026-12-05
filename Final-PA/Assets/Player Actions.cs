using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    private Animator anim;
    private bool moving = false;
    private bool light = false;
    private bool heavy = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
