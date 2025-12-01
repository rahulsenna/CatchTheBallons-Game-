using UnityEngine;

public class MobileSettings : MonoBehaviour
{
    private void Awake()
    {
        SetupMobileOrientation();
    }

    private void SetupMobileOrientation()
    {
        #if UNITY_ANDROID || UNITY_IOS
        // Lock to landscape
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        
        // Allow both landscape orientations
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        
        // Disable portrait
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        #endif
    }
}
