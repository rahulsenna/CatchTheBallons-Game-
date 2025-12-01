using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class KeyBindButton : MonoBehaviour
{
    [SerializeField] private string actionName; // e.g., "PitchUp", "RollLeft"
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private Button button;
    
    private bool isListening = false;
    private Color originalColor;
    private ColorBlock colors;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(StartListening);
        colors = button.colors;
        originalColor = colors.normalColor;
        UpdateKeyDisplay();
    }

    private void StartListening()
    {
        isListening = true;
        keyText.text = "...";
        
        // Visual feedback
        colors.normalColor = Color.yellow;
        button.colors = colors;
    }

    private void Update()
    {
        if (isListening && Input.anyKeyDown)
        {
            // Get the pressed key
            foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode) && keyCode != KeyCode.Mouse0)
                {
                    // Rebind the key
                    InputSettings.Instance.RebindKey(actionName, keyCode);
                    isListening = false;
                    UpdateKeyDisplay();
                    
                    // Restore button color
                    colors.normalColor = originalColor;
                    button.colors = colors;
                    break;
                }
            }
        }
    }

    private void UpdateKeyDisplay()
    {
        KeyCode currentKey = InputSettings.Instance.GetKeyBinding(actionName);
        keyText.text = FormatKeyName(currentKey);
    }

    private string FormatKeyName(KeyCode key)
    {
        // Clean up key names for display
        string keyName = key.ToString();
        
        if (keyName.StartsWith("Left"))
            return keyName.Substring(4);
        if (keyName.StartsWith("Right"))
            return keyName.Substring(5);
        
        return keyName;
    }

    private void OnEnable()
    {
        UpdateKeyDisplay();
    }
}
