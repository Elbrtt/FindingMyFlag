using System.Collections;
using TMPro;
using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 4f;
    [SerializeField] private TextMeshProUGUI detectText;

    private MovemenComponent movementComponent;
    private Rigidbody rigidBody;

    public bool isDetected;
    private bool isMoving;

    private void Awake()
    {
        movementComponent = GetComponent<MovemenComponent>();
        rigidBody = GetComponent<Rigidbody>();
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
        Vector2 moveInput = GameInput.Instance.GetMovementVectorNormalized();

        float moveDistance = movementComponent.GetSpeed() * Time.deltaTime;
        Vector3 moveDir = new Vector3(moveInput.x, 0, moveInput.y);

        isMoving = moveInput != Vector2.zero;

        transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotateSpeed);

        rigidBody.linearVelocity = new Vector3(moveInput.x,0,moveInput.y) * 5f;
        //movementComponent.Move(moveDir, moveDistance);
    }

    private IEnumerator ResetDetect()
    {
        yield return new WaitForSeconds(2f);
        isDetected = false;
    }

    public bool IsPlayerMoving() => isMoving;
}
