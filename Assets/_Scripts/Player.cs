using System.Collections;
using TMPro;
using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 4f;
    [SerializeField] private float playerSpeed = 3f;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayHeight = 1f;
    [SerializeField] private float rayDistance = 3f;
    [SerializeField] private float groundOffset = 0f;
    [SerializeField] private float maxVerticalSpeed = 20f;

    private bool isDetected;
    private Rigidbody rigidBody;
    private Vector2 moveInput;

    private bool isMoving;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        moveInput = GameInput.Instance.GetMovementVectorNormalized();
        isMoving = moveInput != Vector2.zero;
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector3 moveDir = new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 horizontalVector = moveDir * playerSpeed;

        float yVector = GroundSnap(horizontalVector);
        rigidBody.linearVelocity = new Vector3(horizontalVector.x,yVector,horizontalVector.z);

        if (isMoving)
        {
            Quaternion target = Quaternion.LookRotation(moveDir);
            rigidBody.MoveRotation(Quaternion.Slerp(rigidBody.rotation, target, rotateSpeed * Time.fixedDeltaTime));
        }
    }

    private float GroundSnap(Vector3 horizontalVelocity)
    {
        Vector3 predicted = rigidBody.position + horizontalVelocity * Time.fixedDeltaTime;
        Vector3 origin = predicted + Vector3.up * rayHeight;
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                rayHeight + rayDistance, groundLayer, QueryTriggerInteraction.Ignore))
        {
            return 0f;
        }

        float targetY = hit.point.y + groundOffset;
        float vy = (targetY - rigidBody.position.y) / Time.fixedDeltaTime;
        return Mathf.Clamp(vy, -maxVerticalSpeed, maxVerticalSpeed);
    }

    public void OnDetected()
    {
        if (isDetected) return;

        PlayerDetectedUI.Instance.ToggleDetected();
        isDetected = true;
    }

    public void RestartPlayerToSpawnPoint()
    {
        transform.position = GameManager.Instance.GetCurrentSpawnPoint().transform.position;
    }

    public bool IsPlayerMoving() => isMoving;
    public bool IsPlayerDetected() => isDetected;
    public bool ResetDetected() => isDetected = false;
}
