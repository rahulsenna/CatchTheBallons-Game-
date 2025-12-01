using System.Collections.Generic;
using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private float spawnDistance = 100f;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float horizontalSpread = 50f;
    [SerializeField] private float verticalSpread = 30f;
    [SerializeField] private int maxCollectibles = 20;
    [SerializeField] private int collected = 0;

    private Transform planeTransform;
    private float spawnTimer;
    private List<GameObject> activeCollectibles = new();

    private void Start()
    {
        planeTransform = transform;
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        // Remove null entries (collected items)
        activeCollectibles.RemoveAll(item => item == null);
        
        spawnTimer -= Time.deltaTime;
        
        // Only spawn if no collectibles ahead AND under max limit
        if (spawnTimer <= 0f && activeCollectibles.Count < maxCollectibles && !HasCollectiblesAhead())
        {
            SpawnCollectible();
            spawnTimer = spawnInterval;
        }
    }

    private bool HasCollectiblesAhead()
    {
        foreach (GameObject collectible in activeCollectibles)
        {
            if (collectible == null) continue;
            
            // Calculate direction to collectible
            Vector3 directionToCollectible = (collectible.transform.position - planeTransform.position).normalized;
            
            // Use dot product to check if it's in front [web:27][web:30]
            float dotProduct = Vector3.Dot(planeTransform.forward, directionToCollectible);
            
            // If dot > 0, collectible is ahead of the plane
            if (dotProduct > 0)
            {
                return true;
            }
        }
        
        return false;
    }

    private void SpawnCollectible()
    {
        Vector3 forwardPosition = planeTransform.position + planeTransform.forward * spawnDistance;
        float randomX = Random.Range(-horizontalSpread, horizontalSpread);
        float randomY = Random.Range(-verticalSpread, verticalSpread);
        Vector3 spawnPosition = forwardPosition + planeTransform.right * randomX + planeTransform.up * randomY;
        
        GameObject collectible = Instantiate(collectiblePrefab, spawnPosition, Quaternion.identity);
        activeCollectibles.Add(collectible);
        
        // Add cleanup and trail components
        collectible.AddComponent<CollectibleCleanup>().Initialize(planeTransform, this);
        collectible.AddComponent<CollectibleTrail>().Initialize(planeTransform);
    }

    public void OnCollectibleDestroyed()
    {
        collected++;
        // Called when collectibles are cleaned up
    }
}
