using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float counterTime = 5f;

    public ToyCarScript player1;
    public ToyCarScript player2;

    public bool car1ready = false;
    public bool car2ready = true;

    public CameraScript cameraScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckCars()
    {
        if (car1ready && car2ready)
        {
            player1.canDrive = true;
            player2.canDrive = true;
        }
    }
}
