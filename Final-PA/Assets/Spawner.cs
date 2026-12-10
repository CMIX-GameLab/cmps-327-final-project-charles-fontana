using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static Spawner SP;
    public GameObject enemy;
    public int numEnemy = 10;
    public GameObject[] allenemy;
    public Vector3 boundry = new Vector3(5, 5, 5);
    public Vector3 target = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        allenemy = new GameObject[numEnemy];
        for (int i = 0; i < numEnemy; i++)
        {
            Vector3 pos = this.transform.position + new Vector3(Random.Range(-boundry.x, boundry.x), Random.Range(-boundry.y, boundry.y), Random.Range(-boundry.z, boundry.z));
            allenemy[i] = Instantiate(enemy, pos, Quaternion.identity);
            //allenemy[i].AddComponent<Melee_Move>
            //allBoids[i].AddComponent<Flocking>;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
