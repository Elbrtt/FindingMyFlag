using System.Collections;
using TMPro;
using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 4f;
    [SerializeField] private float playerSpeed = 3f;
    [SerializeField] private TextMeshProUGUI detectText;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayHeight = 1f;
    [SerializeField] private float rayDistance = 3f;
    [SerializeField] private float groundOffset = 0f;
    [SerializeField] private float maxVerticalSpeed = 20f;


    private Rigidbody rigidBody;
    private Vector2 moveInput;

    public bool isDetected;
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
        if(isDetected)
        {
            detectText.text = "detected";
            detectText.color = Color.red;
            StartCoroutine(ResetDetect());
        }
        else
        {
            detectText.text = "not detected";
            detectText.color = Color.white;
        }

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

    float GroundSnap(Vector3 horizontalVelocity)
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

    private IEnumerator ResetDetect()
    {
        yield return new WaitForSeconds(2f);
        isDetected = false;
    }

    public bool IsPlayerMoving() => isMoving;
}
