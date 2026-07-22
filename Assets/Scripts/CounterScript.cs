using UnityEngine;

public class CounterScript : MonoBehaviour
{

    [SerializeField] int counter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Fire1"))
        {
            counter--;
            print(counter);
        }
    }
}
