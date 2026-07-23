using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class CounterScript : MonoBehaviour
{
    public JudgeScript judgeScript; 
    public CameraScript cameraScript; 
    [SerializeField] int playerNumber;
    [SerializeField] float counter;
    [SerializeField] float storedConter;
    [SerializeField] bool counterOn;
    [SerializeField] bool retry = false;
    [SerializeField] Transform[] levelStartPoint;

    // Start time variables if P2 is COM
    [SerializeField] float NPCcount;
    [SerializeField] float NPCcountMin = 0.5f;
    [SerializeField] float NPCcountMax = 1.0f;

    [SerializeField] Rigidbody myRB;
    [SerializeField] float jumpForce;
    [SerializeField] float minJumpForce = 5f;
    [SerializeField] float maxJumpForce = 20f;

    [SerializeField] string PlayerName;
    [SerializeField] GameObject PlayerText;
    [SerializeField] GameObject Countdown;
    public GameObject[] playerStars;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NPCcount = Random.Range(NPCcountMin, NPCcountMax);
        storedConter = counter;
        myRB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (counterOn)
        {
            counter -= Time.deltaTime;
            Countdown.GetComponent<TextMeshProUGUI>().text = counter.ToString("F1");
            //print(playerNumber + ": " + counter);

            if (counter < judgeScript.countDown * 0.7f)
            {
                Countdown.GetComponent<TextMeshProUGUI>().text = "";
            }

            if (playerNumber == 0)
            {
                if (counter < NPCcount)
                {
                    StopCounting();
                }
            }

            if ((playerNumber == 1 && Input.GetButtonDown("Fire1")) || (playerNumber == 2 && Input.GetButtonDown("Fire1")))
            {
                StopCounting();
            }
        }


    }

    public void StopCounting()
    {
        cameraScript.canMove = false;
        counterOn = false;
        float t = 1f - (counter / 5f);
        jumpForce = Mathf.Lerp(minJumpForce, maxJumpForce, t);
        if(counter > 0f)
        {
            myRB.AddForce(transform.forward * jumpForce, ForceMode.Impulse);
        }
        else
        {
            myRB.AddForce(transform.forward * 0f, ForceMode.Impulse);
        }

        StartCoroutine(Retry());
    }

    public IEnumerator Retry()
    {
        if(playerNumber == 1)
        {
            judgeScript.P1Score = counter;
            //judgeScript.Judge();
        }
        else
        {
            judgeScript.P2Score = counter;

        }
        yield return new WaitForSeconds(1f);
        PlayerText.GetComponent<TextMeshProUGUI>().text = PlayerName + ": " + counter.ToString("F2");
        yield return new WaitForSeconds(2f);
        judgeScript.CheckPlayers();
    }

    public void NewGame()
    {
        print("Poof");
            if (judgeScript.P1Stars >= 3 || judgeScript.P2Stars >= 3)
            {
                SceneManager.LoadScene(0);
            }

            NPCcount = Random.Range(NPCcountMin, NPCcountMax);
            counter = judgeScript.countDown;
            PlayerText.GetComponent<TextMeshProUGUI>().text = PlayerName + ": ";
            counterOn = true;
            retry = false;
            judgeScript.playersReady = 0;       
    }

    public void Freeze(int level)
    {
        myRB.linearVelocity = Vector3.zero;
        counterOn = false;
        StartCoroutine(ReturnPosition(level));
    }

    public IEnumerator ReturnPosition(int level)
    {
        yield return new WaitForSeconds(2f);
        transform.position = levelStartPoint[level].position;
        counter = judgeScript.countDown;
        NewGame();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.CompareTag("Goal"))
        {
            print("Landed");
            judgeScript.Judge(playerNumber);
        }
    }
}
