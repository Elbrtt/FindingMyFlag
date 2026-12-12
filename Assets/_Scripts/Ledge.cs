using UnityEngine;

public class Ledge : MonoBehaviour
{
    [Header("Shape")]
    [SerializeField] private float halfWidth = 1f;
    [SerializeField] private float minHeightBelow = 0.3f;

    [Header("Climb Placement")]
    [SerializeField] private float standOffset = 0.4f;
    [SerializeField] private float climbForward = 0.6f;

    [Header("UI")]
    [SerializeField] private GameObject indicator;

    private void Awake() => ShowIndicator(false);

    private void OnTriggerEnter(Collider other)
    {
        PlayerGrab grab = other.GetComponentInParent<PlayerGrab>();
        if (grab != null) grab.SetNearbyLedge(this);
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerGrab grab = other.GetComponentInParent<PlayerGrab>();
        if (grab != null) grab.ClearNearbyLedge(this);
    }

    public void ShowIndicator(bool show)
    {
        if (indicator != null && indicator.activeSelf != show)
            indicator.SetActive(show);
    }

    public bool CanClimbFrom(Vector3 playerPos) =>
        playerPos.y < transform.position.y - minHeightBelow;

    public float GetOffset(Vector3 worldPos) =>
        Mathf.Clamp(Vector3.Dot(worldPos - transform.position, transform.right), -halfWidth, halfWidth);

    public Vector3 GetStandPosition(float offset) =>
        transform.position + transform.right * offset - transform.forward * standOffset;

    public Vector3 GetClimbPosition(float offset) =>
        transform.position + transform.right * offset + transform.forward * climbForward;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position - transform.right * halfWidth,
                        transform.position + transform.right * halfWidth);
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, transform.forward);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(GetStandPosition(0f), 0.15f);
        Gizmos.DrawWireSphere(GetClimbPosition(0f), 0.15f);
    }
}
