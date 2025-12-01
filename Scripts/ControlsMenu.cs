using UnityEngine;

public class ControlsMenu : MonoBehaviour
{
    public void ResetAllKeys()
    {
        InputSettings.Instance.ResetToDefaults();
        
        // Refresh all button displays
        KeyBindButton[] buttons = FindObjectsOfType<KeyBindButton>();
        foreach (var button in buttons)
        {
            button.SendMessage("UpdateKeyDisplay", SendMessageOptions.DontRequireReceiver);
        }
    }

    public void BackToMainMenu()
    {
        FindObjectOfType<MenuManager>().ShowMainMenu();
    }
}
