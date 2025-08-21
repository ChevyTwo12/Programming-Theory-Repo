using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool gameOver = false;
    public bool hasPlayedFallSound = false;
    public int collectiblesHeld = 0;

    public GameObject focalPoint;
    public AudioClip crashSound;
    public AudioClip fallSound;

    private float speed = 5.0f;

    private Rigidbody playerRb;
    
    private AudioSource playerAudio;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();

        playerAudio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        MovementInput();

        PlayerFell();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            Destroy(other.gameObject);
            collectiblesHeld++;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            playerAudio.PlayOneShot(crashSound, 1.0f);
        }
    }

    private void PlayerFell()
    {
        if (!hasPlayedFallSound && transform.position.y < -10.0f)
        {
            gameOver = true;
            playerAudio.PlayOneShot(fallSound, 1.0f);
            hasPlayedFallSound = true;
        }
    }

    private void MovementInput()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * speed * forwardInput);
    }

}
