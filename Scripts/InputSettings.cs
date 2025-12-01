using UnityEngine;

public class InputSettings : MonoBehaviour
{
    public static InputSettings Instance { get; private set; }

    [Header("Key Bindings")]
    public KeyCode pitchUpKey = KeyCode.UpArrow;
    public KeyCode pitchDownKey = KeyCode.DownArrow;
    public KeyCode rollLeftKey = KeyCode.LeftArrow;
    public KeyCode rollRightKey = KeyCode.RightArrow;
    public KeyCode yawLeftKey = KeyCode.A;
    public KeyCode yawRightKey = KeyCode.D;
    public KeyCode throttleUpKey = KeyCode.W;
    public KeyCode throttleDownKey = KeyCode.S;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadBindings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public float GetAxis(string axisName)
    {
        switch (axisName)
        {
            case "Pitch":
                if (Input.GetKey(pitchUpKey)) return 1f;
                if (Input.GetKey(pitchDownKey)) return -1f;
                return 0f;
            
            case "Roll":
                if (Input.GetKey(rollRightKey)) return 1f;
                if (Input.GetKey(rollLeftKey)) return -1f;
                return 0f;
            
            case "Yaw":
                if (Input.GetKey(yawRightKey)) return 1f;
                if (Input.GetKey(yawLeftKey)) return -1f;
                return 0f;
            
            default:
                return 0f;
        }
    }

    public bool GetThrottleUp() => Input.GetKey(throttleUpKey);
    public bool GetThrottleDown() => Input.GetKey(throttleDownKey);

    public void RebindKey(string action, KeyCode newKey)
    {
        switch (action)
        {
            case "PitchUp": pitchUpKey = newKey; break;
            case "PitchDown": pitchDownKey = newKey; break;
            case "RollLeft": rollLeftKey = newKey; break;
            case "RollRight": rollRightKey = newKey; break;
            case "YawLeft": yawLeftKey = newKey; break;
            case "YawRight": yawRightKey = newKey; break;
            case "ThrottleUp": throttleUpKey = newKey; break;
            case "ThrottleDown": throttleDownKey = newKey; break;
        }
        SaveBindings();
    }

    public KeyCode GetKeyBinding(string action)
    {
        switch (action)
        {
            case "PitchUp": return pitchUpKey;
            case "PitchDown": return pitchDownKey;
            case "RollLeft": return rollLeftKey;
            case "RollRight": return rollRightKey;
            case "YawLeft": return yawLeftKey;
            case "YawRight": return yawRightKey;
            case "ThrottleUp": return throttleUpKey;
            case "ThrottleDown": return throttleDownKey;
            default: return KeyCode.None;
        }
    }

    public void ResetToDefaults()
    {
        pitchUpKey = KeyCode.UpArrow;
        pitchDownKey = KeyCode.DownArrow;
        rollLeftKey = KeyCode.LeftArrow;
        rollRightKey = KeyCode.RightArrow;
        yawLeftKey = KeyCode.A;
        yawRightKey = KeyCode.D;
        throttleUpKey = KeyCode.W;
        throttleDownKey = KeyCode.S;
        SaveBindings();
    }

    private void SaveBindings()
    {
        PlayerPrefs.SetInt("PitchUp", (int)pitchUpKey);
        PlayerPrefs.SetInt("PitchDown", (int)pitchDownKey);
        PlayerPrefs.SetInt("RollLeft", (int)rollLeftKey);
        PlayerPrefs.SetInt("RollRight", (int)rollRightKey);
        PlayerPrefs.SetInt("YawLeft", (int)yawLeftKey);
        PlayerPrefs.SetInt("YawRight", (int)yawRightKey);
        PlayerPrefs.SetInt("ThrottleUp", (int)throttleUpKey);
        PlayerPrefs.SetInt("ThrottleDown", (int)throttleDownKey);
        PlayerPrefs.Save();
    }

    private void LoadBindings()
    {
        pitchUpKey = (KeyCode)PlayerPrefs.GetInt("PitchUp", (int)KeyCode.UpArrow);
        pitchDownKey = (KeyCode)PlayerPrefs.GetInt("PitchDown", (int)KeyCode.DownArrow);
        rollLeftKey = (KeyCode)PlayerPrefs.GetInt("RollLeft", (int)KeyCode.LeftArrow);
        rollRightKey = (KeyCode)PlayerPrefs.GetInt("RollRight", (int)KeyCode.RightArrow);
        yawLeftKey = (KeyCode)PlayerPrefs.GetInt("YawLeft", (int)KeyCode.A);
        yawRightKey = (KeyCode)PlayerPrefs.GetInt("YawRight", (int)KeyCode.D);
        throttleUpKey = (KeyCode)PlayerPrefs.GetInt("ThrottleUp", (int)KeyCode.W);
        throttleDownKey = (KeyCode)PlayerPrefs.GetInt("ThrottleDown", (int)KeyCode.D);
    }
}
