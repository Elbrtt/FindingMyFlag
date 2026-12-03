using System.Collections;
using TMPro;
using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 4f;
    [SerializeField] private float playerSpeed = 3f;
    [SerializeField] private TextMeshProUGUI detectText;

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

    private void LateUpdate()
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
        rigidBody.linearVelocity = moveDir * playerSpeed;

        if (isMoving)
        {
            Quaternion target = Quaternion.LookRotation(moveDir);
            rigidBody.MoveRotation(Quaternion.Slerp(rigidBody.rotation, target, rotateSpeed * Time.fixedDeltaTime));
        }
    }

    private IEnumerator ResetDetect()
    {
        yield return new WaitForSeconds(2f);
        isDetected = false;
    }

    public bool IsPlayerMoving() => isMoving;
}
