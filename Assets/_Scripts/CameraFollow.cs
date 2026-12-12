using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Player player;
    [Range(0, 1f)]
    [SerializeField] private float zFollow = 0f;

    private float fixedZ;

    private void Start()
    {
        fixedZ = player.transform.position.z;
    }

    private void LateUpdate()
    {
        Vector3 pos = player.transform.position;
        pos.z = Mathf.Lerp(fixedZ, player.transform.position.z, zFollow);
        transform.position = pos;
    }
}
