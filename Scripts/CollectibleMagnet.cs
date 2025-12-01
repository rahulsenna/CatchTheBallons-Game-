using UnityEngine;

public class CollectibleMagnet : MonoBehaviour
{
    [Header("Aim Assist Settings")]
    [SerializeField] private float detectionRadius = 30f;
    [SerializeField] private float maxAttractionAngle = 45f;
    [SerializeField] private float attractionForce = 50f;
    [SerializeField] private float attractionTorque = 20f;
    [SerializeField] private LayerMask collectibleLayer;
    [SerializeField] private bool showDebugGizmos = true;

    private Rigidbody planeRb;
    private Transform planeTransform;

    private void Start()
    {
        planeRb = GetComponent<Rigidbody>();
        planeTransform = transform;
    }

    private void FixedUpdate()
    {
        GameObject nearestCollectible = FindNearestCollectibleInCone();
        
        if (nearestCollectible != null)
        {
            ApplyAttractionForce(nearestCollectible.transform);
        }
    }

    private GameObject FindNearestCollectibleInCone()
    {
        Collider[] collectiblesInRange = Physics.OverlapSphere(planeTransform.position, detectionRadius, collectibleLayer);
        
        GameObject nearest = null;
        float smallestAngle = maxAttractionAngle;

        foreach (Collider col in collectiblesInRange)
        {
            Vector3 directionToCollectible = (col.transform.position - planeTransform.position).normalized;
            
            // Calculate angle between plane's forward direction and collectible [web:62][web:65]
            float angle = Vector3.Angle(planeTransform.forward, directionToCollectible);
            
            // Only consider collectibles within the cone angle
            if (angle < smallestAngle)
            {
                smallestAngle = angle;
                nearest = col.gameObject;
            }
        }

        return nearest;
    }

    private void ApplyAttractionForce(Transform target)
    {
        Vector3 directionToTarget = (target.position - planeTransform.position).normalized;
        float distance = Vector3.Distance(planeTransform.position, target.position);
        
        // Calculate angle-based falloff (stronger when aimed directly at target)
        float angle = Vector3.Angle(planeTransform.forward, directionToTarget);
        float angleFalloff = 1f - (angle / maxAttractionAngle);
        
        // Calculate distance-based falloff (stronger when closer)
        float distanceFalloff = 1f - (distance / detectionRadius);
        
        // Combined strength multiplier
        float strength = angleFalloff * distanceFalloff;
        
        // Apply subtle force toward target [web:66][web:69]
        Vector3 attractionForceVector = directionToTarget * attractionForce * strength;
        planeRb.AddForce(attractionForceVector);
        
        // Apply gentle rotation assist [web:62][web:64]
        Vector3 targetRotation = Vector3.Cross(planeTransform.forward, directionToTarget);
        planeRb.AddTorque(targetRotation * attractionTorque * strength);
    }

    private void OnDrawGizmos()
    {
        if (!showDebugGizmos || planeTransform == null) return;
        
        // Draw detection sphere
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(planeTransform.position, detectionRadius);
        
        // Draw cone visualization
        Gizmos.color = Color.green;
        Vector3 forward = planeTransform.forward * detectionRadius;
        Vector3 right = Quaternion.Euler(0, maxAttractionAngle, 0) * forward;
        Vector3 left = Quaternion.Euler(0, -maxAttractionAngle, 0) * forward;
        
        Gizmos.DrawLine(planeTransform.position, planeTransform.position + right);
        Gizmos.DrawLine(planeTransform.position, planeTransform.position + left);
    }
}
