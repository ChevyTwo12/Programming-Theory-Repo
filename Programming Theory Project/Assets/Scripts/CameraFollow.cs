using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    public Vector3 offset = new Vector3(0, 2.5f, -3);

    private void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }

}
