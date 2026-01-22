using UnityEngine;
using Bhaptics.SDK2;

public class GloveHapticTester : MonoBehaviour
{
    void Start()
    {
        Debug.Log(" Testing glove haptic event: knife_touch_right");

        // Try to play the deployed haptic pattern (from Designer → Player)
        BhapticsLibrary.Play("knife_touch_right");
       
    }
}
