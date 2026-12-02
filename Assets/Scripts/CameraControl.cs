using UnityEngine;
using UnityEngine.InputSystem;
public class CameraControl : MonoBehaviour
{
    public GameObject player;
    public float sensitivity = 0.2f; // 0.1f - 0.5f works best for Mouse.delta

    public float distance = 23;//used to be 23.6
    private float yaw;
    private float pitch;


    
    void Start()
    {
        if (player == null) return;

        // 1. Calculate initial distance and angles based on your Editor placement
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player == null || Mouse.current == null) return;

        // 2. Rotate camera while right-clicking
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            yaw += delta.x * sensitivity;
            pitch -= delta.y * sensitivity;
            pitch = Mathf.Clamp(pitch, 10f, 80f);
        }

        // 3. Apply rotation and position around the player
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 currentOffset = rotation * new Vector3(0f, 0f, -distance);

        transform.position = player.transform.position + currentOffset;
        transform.LookAt(player.transform.position);
    }
}
