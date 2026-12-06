using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform teleportDestination;
    [SerializeField] private bool matchDestinationRotation = false;
    // Seconds after a teleport during which portals ignore the player, so landing
    // inside the destination portal does not immediately teleport the player back.
    [SerializeField] private float teleportCooldown = 0.5f;

    private static float _lastTeleportTime = float.NegativeInfinity;

    private void OnTriggerEnter(Collider other)
    {

        if (teleportDestination == null || !other.CompareTag("Player"))
            return;

        if (Time.time - _lastTeleportTime < teleportCooldown)
            return;

        _lastTeleportTime = Time.time;
        // Shift by the fixed portal -> destination x-delta instead of snapping to the
        // destination position, so the teleport distance is always exactly the same no
        // matter where inside the trigger the object entered. y/z are kept as-is to
        // avoid a visible jump in those axes.
        Vector3 position = other.transform.position;
        float deltaX = teleportDestination.position.x - transform.position.x;
        other.transform.position = new Vector3(position.x + deltaX, position.y, position.z);

        Physics.SyncTransforms();
    }
}
