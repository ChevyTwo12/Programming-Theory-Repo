using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public GameObject focalPoint;

    private float speed = 5.0f;
    private Rigidbody playerRb;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * speed * forwardInput);
    }

}
