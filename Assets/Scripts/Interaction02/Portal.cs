using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform teleportDestination;
    [SerializeField] private bool matchDestinationRotation = false;

    private void OnTriggerEnter(Collider other)
    {
        if (teleportDestination == null || !other.CompareTag("Player"))
            return;
        
        other.transform.position = teleportDestination.position;
        
        Physics.SyncTransforms();
    }
}