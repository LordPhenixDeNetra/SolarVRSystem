// Script: VRTeleport.cs
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRTeleport : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float teleportSpeed = 10f;
    
    public void TeleportToPosition(Vector3 targetPosition)
    {
        StartCoroutine(SmoothTeleport(targetPosition));
    }
    
    private System.Collections.IEnumerator SmoothTeleport(Vector3 target)
    {
        Vector3 startPosition = playerTransform.position;
        float elapsed = 0f;
        float duration = 1f;
        
        while (elapsed < duration)
        {
            playerTransform.position = Vector3.Lerp(startPosition, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        playerTransform.position = target;
    }
}