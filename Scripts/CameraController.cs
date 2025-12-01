using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Tooltip("Camera transform")]
    [SerializeField] Transform pov;
    [SerializeField] float speed;
    // [SerializeField] float minHeight = 0.5f;

    private Vector3 target;

    private void Update()
    {
        target = pov.position;
    }

    private void FixedUpdate()
    {
        Vector3 newPosition = Vector3.MoveTowards(transform.position, target, Time.deltaTime * speed);
        
        // newPosition.y = Mathf.Max(newPosition.y, minHeight);
        
        transform.position = newPosition;
        transform.forward = pov.forward;
    }
}
