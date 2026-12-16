using System.Collections;
using TMPro;
using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 4f;
    [SerializeField] private float playerSpeed = 3f;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundOffset = 0f;
    [SerializeField] private float probeRadius = 0.25f;
    [SerializeField] private float stepHeight = 0.35f;
    [SerializeField] private float snapDownDistance = 0.5f;
    [SerializeField] private float maxSnapSpeed = 20f;

    [SerializeField] private float gravity = 25f;
    [SerializeField] private float maxFallSpeed = 20f;

    [SerializeField] private float respawnGraceTime = 1f;

    private PlayerGrab grab;
    private bool isDetected;
    private Rigidbody rigidBody;
    private Vector2 moveInput;

    private bool isMoving;
    private bool movementLocked;
    private float immuneUntil;
    private float verticalVelocity;

    private void Awake()
    {
        grab = GetComponent<PlayerGrab>();
        rigidBody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        moveInput = GameInput.Instance.GetMovementVectorNormalized();
        isMoving =!movementLocked && moveInput != Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (movementLocked) return;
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
        Vector3 origin = predicted + Vector3.up * (stepHeight + probeRadius);
        float distance = stepHeight + snapDownDistance;

        if (Physics.SphereCast(origin, probeRadius, Vector3.down, out RaycastHit hit,
            distance, groundLayer, QueryTriggerInteraction.Ignore))
        {
            verticalVelocity = 0f;
            float targetY = hit.point.y + groundOffset;
            float veloY = (targetY - rigidBody.position.y) / Time.fixedDeltaTime;
            return Mathf.Clamp(veloY, -maxSnapSpeed, maxSnapSpeed);
        }

        verticalVelocity = Mathf.Max(verticalVelocity - gravity * Time.fixedDeltaTime, -maxFallSpeed);
        return verticalVelocity;
    }

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;
        verticalVelocity = 0f;
        if (locked) rigidBody.linearVelocity = Vector3.zero;
        rigidBody.isKinematic = locked;
    }

    public void MoveBy(Vector3 delta)
    {
        Vector3 pos = rigidBody.position + delta;
        rigidBody.position = pos;
        transform.position = pos;
    }

    public void OnDetected()
    {
        if (isDetected || Time.time < immuneUntil) return;
        if (GameManager.Instance.gameState != GameState.Playing) return;

        isDetected = true;
        GameManager.Instance.SetState(GameState.Detected);
    }

    public void Respawn()
    {
        if (grab != null) grab.ForceRelease();
        Vector3 pos = GameManager.Instance.GetCurrentSpawnPoint().transform.position;

        rigidBody.linearVelocity = Vector3.zero;
        verticalVelocity = 0f;
        rigidBody.position = pos;
        transform.position = pos;
        Physics.SyncTransforms();

        isDetected = false;
        immuneUntil = Time.time + respawnGraceTime;
        GameManager.Instance.SetState(GameState.Playing);
    }

    public bool IsPlayerMoving() => isMoving;
    public bool IsPlayerDetected() => isDetected;
    public bool IsFalling() => verticalVelocity != 0;
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 top = transform.position + Vector3.up * (stepHeight + probeRadius);
        Vector3 bottom = transform.position + Vector3.up * (probeRadius - snapDownDistance);
        Gizmos.DrawWireSphere(top, probeRadius);
        Gizmos.DrawWireSphere(bottom, probeRadius);
        Gizmos.DrawLine(top, bottom);
    }
}
