using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
    public float speed = 500f;
    public GameManager gameManager;

    private Rigidbody rb;
    private float movementX;
    private float movementY;

    private Vector3 spawnPosition = new Vector3(9.88f, 0.5f, 0f);

    public Camera aimCamera;
    public Image powerMeter;
    private float startY;
    private float powerRatio;
    private bool shotQueued;
    
    public float maxPullDistance = 300f;
    public float maxForce = 40f;
    private Vector2 startPosition;
    private Vector2 currentPosition;
    private Vector3 queuedImpulse;
    private float cancelRadius = 1f;

    private bool isCharging;
    private bool isCancelled;
    public void OnClick()
    {
        Debug.Log("Button clicked");
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementV = movementValue.Get<Vector2>();

        movementX = movementV.x;
        movementY = movementV.y;
    }   
    void StartCharging()
    {
        startPosition = Mouse.current.position.ReadValue();

        startY = startPosition.y;

        isCharging = true;
        isCancelled = false;
        powerRatio = 0f;
    }

    void UpdateCharging()
    {
        currentPosition = Mouse.current.position.ReadValue();

        float pullDistance = startY - currentPosition.y;

        powerRatio = Mathf.Clamp01(
            pullDistance / maxPullDistance
        );

        float distance = Vector2.Distance(
            startPosition,
            currentPosition
        );

        isCancelled = distance <= cancelRadius;

        powerMeter.fillAmount = powerRatio;
    }

    void ReleaseShot()
    {
        if (isCancelled || powerRatio <= 0f)
        {
            Debug.Log("Shot cancelled");

            powerMeter.fillAmount = 0f;
            isCharging = false;

            return;
        }

        Vector3 direction =
            aimCamera.transform.forward;

        direction.y = 0f;
        direction.Normalize();

        float force = powerRatio * maxForce;

        queuedImpulse = direction * force;
        shotQueued = true;

        powerMeter.fillAmount = 0f;
        isCharging = false;
    }
    void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCharging();
        }

        if (isCharging && Mouse.current.leftButton.isPressed)
        {
            UpdateCharging();
        }

        if (isCharging && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            UpdateCharging();
            ReleaseShot();
        }
    }
    void FixedUpdate()
    {
        if (shotQueued)
        {
            rb.AddForce(
                queuedImpulse,
                ForceMode.Impulse
            );

            shotQueued = false;

            Debug.Log("Shot");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Hole"))
        {
            rb.position = spawnPosition;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            gameManager.AddPenalty();
        }
    }
}