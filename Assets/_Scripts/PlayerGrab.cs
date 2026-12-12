using System.Collections;
using UnityEngine;

public class PlayerGrab : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private PlayerVisual visual;
    [SerializeField] private float regrabCooldown = 0.3f;

    public bool IsClimbing { get; private set; }
    private Ledge nearbyLedge;
    private float nextClimbTime;
    private Rigidbody rigidBody;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        GameInput.Instance.OnInteract += HandleInteract;
    }

    private void Update()
    {
        if(nearbyLedge != null)
        {
            nearbyLedge.ShowIndicator(CanClimb());
        }
    }

    private void HandleInteract()
    {
        if (!CanClimb()) return;
        StartCoroutine(ClimbRoutine(nearbyLedge));
    }

    private IEnumerator ClimbRoutine(Ledge ledge)
    {
        IsClimbing = true;
        ledge.ShowIndicator(false);
        player.SetMovementLocked(true);

        float offset = ledge.GetOffset(transform.position);
        Vector3 stand = ledge.GetStandPosition(offset);
        stand.y = transform.position.y;
        Vector3 forward = ledge.transform.forward;
        forward.y = 0f;
        Place(stand, Quaternion.LookRotation(forward.normalized));

        visual.PlayClimb();
        while (visual.IsClimbing) yield return null;

        EndClimb();
    }

    public void ForceRelease()
    {
        StopAllCoroutines();
        visual.CancelClimb();
        EndClimb();
    }

    private void EndClimb()
    {
        IsClimbing = false;
        nextClimbTime = Time.time + regrabCooldown;
        player.SetMovementLocked(false);
    }

    private void Place(Vector3 pos, Quaternion rot)
    {
        rigidBody.position = pos;
        rigidBody.rotation = rot;
        transform.SetPositionAndRotation(pos, rot);
    }

    private void OnDestroy()
    {
        if (GameInput.Instance == null) return;
        GameInput.Instance.OnInteract -= HandleInteract;
    }

    private bool CanClimb() =>
        nearbyLedge != null
        && !IsClimbing
        && Time.time >= nextClimbTime
        && GameManager.Instance.gameState == GameState.Playing
        && nearbyLedge.CanClimbFrom(transform.position);

    public void ClearNearbyLedge(Ledge ledge)
    {
        if (nearbyLedge == null) return;
        ledge.ShowIndicator(false);
        nearbyLedge = null;
    }
    public void SetNearbyLedge(Ledge ledge) => nearbyLedge = ledge;
}
