using UnityEngine;

public class CollectibleTrail : MonoBehaviour
{
    private Transform planeTransform;
    private LineRenderer lineRenderer;
    
    [SerializeField] private Color startColor = Color.yellow;
    [SerializeField] private Color endColor = Color.white;
    [SerializeField] private float lineWidth = 0.2f;

    public void Initialize(Transform plane)
    {
        planeTransform = plane;
        
        // Create and configure LineRenderer
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        
        // Set colors
        lineRenderer.startColor = startColor;
        lineRenderer.endColor = endColor;
        
        // Use a simple material (you can customize this)
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        
        // Disable shadows for performance
        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;
    }

    private void Update()
    {
        if (planeTransform == null || lineRenderer == null) return;
        
        // Update line positions every frame [web:21][web:25]
        lineRenderer.SetPosition(0, transform.position);  // Collectible position
        lineRenderer.SetPosition(1, planeTransform.position);  // Plane position
    }

    private void OnDestroy()
    {
        // Clean up when collectible is destroyed
        if (lineRenderer != null)
        {
            Destroy(lineRenderer);
        }
    }
}
