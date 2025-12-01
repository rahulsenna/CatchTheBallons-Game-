using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private int pointValue = 10;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float volume = 1f;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Notify GameManager [web:75][web:77]
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(pointValue); 
            }
            
            // Play sound
            AudioSource.PlayClipAtPoint(collectSound, transform.position, volume);
            
            Debug.Log($"Collected! +{pointValue} points");
            Destroy(gameObject);
        }
    }
}
