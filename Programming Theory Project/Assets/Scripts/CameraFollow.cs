using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 3, -6);
    public float sensitivity = 3f;
    public float smoothSpeed = 10f;
    public InputActionReference lookAction;

    float currentYaw;

    void OnEnable() => lookAction.action.Enable();
    void OnDisable() => lookAction.action.Disable();

    private void LateUpdate()
    {
        CameraControl();
    }

    private void CameraControl()
    {
        if (player == null) return;

        Vector2 look = lookAction.action.ReadValue<Vector2>();
        currentYaw += look.x * sensitivity * Time.deltaTime;

        Quaternion rotation = Quaternion.Euler(0, currentYaw, 0);
        Vector3 desiredPos = player.position + rotation * offset;

        transform.position = desiredPos;

        transform.LookAt(player.position);
    }

}
