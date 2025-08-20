using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public GameObject focalPoint;

    private float speed = 5.0f;
    private Rigidbody playerRb;
    private int collectiblesHeld = 0;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * speed * forwardInput);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            Destroy(other.gameObject);
            collectiblesHeld++;
        }
    }

}
