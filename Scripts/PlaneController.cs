using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlaneController : MonoBehaviour
{
    
    [Header("Plane Stats")]
    [Tooltip("How much the throttle ramps up or down. ")]
    public float throttleIncrement = 0.1f;
    [Tooltip("Maximum engine thrust when at 100% throttle.")]
    public float maxThrust = 200f;
    [Tooltip("How responsive the plane is when rolling, pitching, and yawing.")]
    public float responsiveness = 10f;
    [Tooltip("How much lift this plane generates as it gains speed.")]
    public float lift = 135f;
    
    [Header("Control Surface Settings")]
    [Tooltip("Minimum speed before controls become effective")]
    public float minControlSpeed = 20f;
    [Tooltip("Speed at which controls reach full effectiveness")]
    public float maxControlSpeed = 100f;
    [Tooltip("Separate pitch sensitivity multiplier")]
    public float pitchSensitivity = 0.2f;
    [Tooltip("Separate yaw sensitivity multiplier")]
    public float yawSensitivity = 0.2f;
    [Tooltip("Separate roll sensitivity multiplier")]
    public float rollSensitivity = 0.8f;

    private float throttle = 20;
    private float roll;
    private float pitch;
    private float yaw;

    Rigidbody rb;
    AudioSource engineSound;
    [SerializeField] TextMeshProUGUI hud;
    [SerializeField] Transform propeller;
    
    private float currentSpeed;
    private float controlEffectiveness;
    
    private float responseModifier
    {
        get
        {
            return rb.mass / 10f * responsiveness * controlEffectiveness;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // rb.interpolation = RigidbodyInterpolation.Interpolate;
        engineSound = GetComponent<AudioSource>();
    }

    private void HandleInputs()
    {
        // roll = Input.GetAxis("Roll");
        // pitch = Input.GetAxis("Pitch");
        // yaw = Input.GetAxis("Yaw");

        roll = InputSettings.Instance.GetAxis("Roll");
        pitch = InputSettings.Instance.GetAxis("Pitch");
        yaw = InputSettings.Instance.GetAxis("Yaw");

        if (InputSettings.Instance.GetThrottleUp())
            throttle += throttleIncrement;
        else if (InputSettings.Instance.GetThrottleDown())
            throttle -= throttleIncrement;

        throttle = Mathf.Clamp(throttle, 0f, 100f);
    }

    private void Update()
    {
        HandleInputs();
        UpdateHUD();
        propeller.Rotate(Vector3.right * throttle);
        engineSound.volume = throttle * 0.01f;
        
        // Calculate current speed and control effectiveness
        currentSpeed = rb.linearVelocity.magnitude;
        controlEffectiveness = Mathf.Clamp01((currentSpeed - minControlSpeed) / (maxControlSpeed - minControlSpeed));
    }

    private void FixedUpdate()
    {
        // Thrust
        rb.AddForce(transform.forward * maxThrust * throttle);
        
        // Control surfaces with speed-dependent effectiveness [web:51][web:54]
        rb.AddTorque(transform.up * yaw * responseModifier * yawSensitivity);
        rb.AddTorque(-transform.right * pitch * responseModifier * pitchSensitivity);
        rb.AddTorque(-transform.forward * roll * responseModifier *  rollSensitivity);

        // Lift
        rb.AddForce(Vector3.up * currentSpeed * lift);
        
        // Add pitch damping for stability
        rb.AddTorque(-rb.angularVelocity.x * transform.right * 0.5f);
    }
    
    private void UpdateHUD()
    {
        hud.text = $"Throttle: {throttle:F0} %\nAirspeed: {(currentSpeed * 3.6).ToString("F0")} km/h\nControl: {controlEffectiveness * 100:F0}%";
        // hud.text = $"Throttle: {throttle:F0} %\nAirspeed: {(currentSpeed * 3.6).ToString("F0")} km/h\nAltitude: {transform.position.y.ToString("F0")} m\nControl: {controlEffectiveness * 100:F0}%";
    }
}
