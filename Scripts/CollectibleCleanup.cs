using UnityEngine;

public class CollectibleCleanup : MonoBehaviour
{
    private Transform planeTransform;
    private CollectibleSpawner spawner;
    private float destroyDistance = 150f;

    public void Initialize(Transform plane, CollectibleSpawner spawnerRef)
    {
        planeTransform = plane;
        spawner = spawnerRef;
    }

    private void Update()
    {
        if (planeTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, planeTransform.position);
        if (distance > destroyDistance)
        {
            spawner.OnCollectibleDestroyed();
            Destroy(gameObject);
        }
    }
}
