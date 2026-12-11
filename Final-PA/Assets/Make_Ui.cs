using UnityEngine;
using UnityEngine.UIElements;

public class Make_Ui : MonoBehaviour
{
    ProgressBar SuperProgress;
    ProgressBar Health;
    public PlayerActions player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        SuperProgress = root.Q<ProgressBar>("SuperProgress");
        Health = root.Q<ProgressBar>("Health");
    }
    // Update is called once per frame
    void Update()
    {
        SuperProgress.value = player.SuperMeter;
        Health.value = player.hp;
        Health.highValue = player.maxHp;

        
            if (SuperProgress.value > 100)
            {
                SuperProgress.style.backgroundColor = Color.red;
            }
            else if (SuperProgress.value > 75)
            {
            SuperProgress.style.backgroundColor = Color.yellow;

        }
        else if (SuperProgress.value > 50)
            {
            SuperProgress.style.backgroundColor = Color.blue;

        }


    }
}
