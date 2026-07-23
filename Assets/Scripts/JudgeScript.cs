using UnityEngine;
using UnityEngine.UI;

public class JudgeScript : MonoBehaviour
{
    public bool landed = false;

    public int playersReady = 0;

    public float P1Score;
    public float P2Score;

    public CounterScript P1;
    public CounterScript P2;
    public CameraScript cameraScript;

    public int P1Stars;
    public int P2Stars;

    public int level = 1;
    public float countDown = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CheckPlayers()
    {
        playersReady++;
        if (playersReady >= 2)
        {
            P1.NewGame();
            P2.NewGame();
            cameraScript.canMove = true;
        }
    }

    public void Judge(int player)
    {

        if (player == 1)
        {
            P1.playerStars[P1Stars].SetActive(true);
            P1Stars++;            
        }

        else if(player == 0 || player == 2)
        {
            P2.playerStars[P2Stars].SetActive(true);
            P2Stars++;
        }
        
        P1.Freeze(level);
        P2.Freeze(level);
        level++;
        
        if(level == 2)
        {
            countDown = 7f;
        }

        if(level == 3)
        {
            countDown = 10f;
        }

        if(level == 4)
        {
            countDown = 15f;
        }

        if(level == 5)
        {
            countDown = 20f;
        }
    }
}
