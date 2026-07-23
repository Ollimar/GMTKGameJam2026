using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToyCarScript : MonoBehaviour
{
    public int carNumber = 1;

    public GameManager gm;
    public CameraScript cameraScript;

    private Rigidbody rb;
    public AnimationCurve pullCurve;
    public Vector3 pullPosition;
    public float power;
    public float minPower;
    public float maxPower;

    public bool canDrive = false;
    public float counter = 5f;
    public GameObject counterText;

    private AudioSource myAudio;

    public AudioClip pullSound;
    public AudioClip releaseSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        myAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

        
        if(carNumber == 1)
        { 
            if (Input.GetButtonDown("Jump") && canDrive)
            {
                myAudio.PlayOneShot(pullSound);
                pullPosition = new Vector3 (transform.position.x,transform.position.y,transform.position.z-2f);
            
            }

            if (Input.GetButton("Jump") && canDrive)
            {
                if(counter >0f)
                {
                    counter -= Time.deltaTime;
                    transform.position = Vector3.Lerp(transform.position, pullPosition, pullCurve.Evaluate(1f) * Time.deltaTime);
                    transform.GetChild(0).eulerAngles = Vector3.Lerp(transform.GetChild(0).eulerAngles, new Vector3(20f, 0f, 0f), 1f * Time.deltaTime);

                    if(counter > gm.counterTime*0.7f)
                    {
                        counterText.GetComponent<TextMeshProUGUI>().text = counter.ToString("F2");
                    }
                    else
                    {
                        counterText.GetComponent<TextMeshProUGUI>().text = "";
                    }
                    //print(counter);
                }
            }

            if (Input.GetButtonUp("Jump") && canDrive)
            {
                if (counter > 0f)
                {
                    transform.GetChild(0).eulerAngles = new Vector3(0f,0f,0f);
                    counterText.GetComponent<TextMeshProUGUI>().text = counter.ToString("F2");
                    float t = 1 - (counter / 5f);
                    power = Mathf.Lerp(minPower, maxPower, t);
                    rb.AddForce(Vector3.forward * power, ForceMode.Impulse);
                    myAudio.PlayOneShot(releaseSound);
                    canDrive = false;
                    counter = gm.counterTime;
                }

                else if (counter <= 0f)
                {
                    transform.GetChild(0).eulerAngles = new Vector3(0f, 0f, 0f); 
                    canDrive = false;
                    counter = gm.counterTime;
                }
            }
        }

        if (carNumber == 2)
        {
            if (Input.GetButtonDown("Submit") && canDrive)
            {
                myAudio.PlayOneShot(pullSound);
                pullPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z - 3f);

            }

            if (Input.GetButton("Submit") && canDrive)
            {
                if (counter > 0f)
                {
                    counter -= Time.deltaTime;
                    transform.position = Vector3.Lerp(transform.position, pullPosition, pullCurve.Evaluate(1f) * Time.deltaTime);

                    if (counter > gm.counterTime * 0.7f)
                    {
                        counterText.GetComponent<TextMeshProUGUI>().text = counter.ToString("F2");
                    }
                    else
                    {
                        counterText.GetComponent<TextMeshProUGUI>().text = "";
                    }
                    //print(counter);
                }
            }

            if (Input.GetButtonUp("Submit") && canDrive)
            {
                if (counter > 0f)
                {
                    counterText.GetComponent<TextMeshProUGUI>().text = counter.ToString("F2");
                    float t = 1 - (counter / 5f);
                    power = Mathf.Lerp(minPower, maxPower, t);
                    rb.AddForce(Vector3.forward * power, ForceMode.Impulse);
                    myAudio.PlayOneShot(releaseSound);
                    canDrive = false;
                    counter = gm.counterTime;
                }

                else if (counter <= 0f)
                {
                    power = 0f;
                    canDrive = false;
                    counter = gm.counterTime;
                }
            }
        }


        if (!canDrive && rb.linearVelocity.z <= 0.3f)
        {
            if (carNumber == 1)
            {
                //cameraScript.canMove = true;
                gm.car1ready = true;
                gm.CheckCars();
            }

            else if (carNumber == 2 || carNumber == 0)
            {
                //cameraScript.canMove = true;
                gm.car2ready = true;
                gm.CheckCars();
            }
        }
    }
}
