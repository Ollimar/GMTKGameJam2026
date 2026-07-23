using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform target1;
    public Transform target2;
    public float smoothTime = 0.5f;
    public Vector3 cameraOffset = new Vector3(0f,2.3f, -1f);
    public bool canMove;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(canMove)
        {
            transform.position = Vector3.Lerp(target1.position - cameraOffset, transform.position, smoothTime * Time.deltaTime);
        }

        /*
        if(canMove)
        {
            Vector3 midPoint = (target1.position + target2.position) * 0.5f;
            float distance = Vector3.Distance(target1.position, target2.position);
            Vector3 target = midPoint + cameraOffset;
            transform.position = Vector3.Lerp(new Vector3(target.x, target.y, target.z - distance), transform.position, 1f * Time.deltaTime);

        }
        */
    }
}
