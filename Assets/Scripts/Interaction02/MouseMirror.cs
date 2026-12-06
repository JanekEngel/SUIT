using UnityEngine;

public class MouseMirror : MonoBehaviour
{
    [SerializeField] private Transform target;
    // World-space offset from the target. Deliberately NOT rotated by the target's
    // rotation, so the mirror stays a steady x-distance away no matter how the
    // player mouse turns.
    // Matches the exact teleport distance in x (Portal 10.25 <-> TeleportDestination -10,
    // Portal 2 -11.25 <-> TeleportDestination 2 9 => 20.25), so a mirror lands exactly
    // where the player was after a teleport and vice versa.
    [SerializeField] private Vector3 offset = new Vector3(20.25f, 0.0f, 0.0f);

    private void LateUpdate()
    {
        if (target == null)
            return;

        // Exact copy of the target's transform, plus a fixed world-x offset.
        transform.position = target.position + offset;
        transform.rotation = target.rotation;
    }
}
