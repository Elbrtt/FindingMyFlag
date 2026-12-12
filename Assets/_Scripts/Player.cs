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

    [SerializeField] private float respawnGraceTime = 1f;

    private PlayerGrab grab;
    private bool isDetected;
    private Rigidbody rigidBody;
    private Vector2 moveInput;


    private bool isMoving;
    private bool movementLocked;
    private float immuneUntil;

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

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;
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
        rigidBody.position = pos;
        transform.position = pos;
        Physics.SyncTransforms();

        isDetected = false;
        immuneUntil = Time.time + respawnGraceTime;
        GameManager.Instance.SetState(GameState.Playing);
    }

    public bool IsPlayerMoving() => isMoving;
    public bool IsPlayerDetected() => isDetected;
}
