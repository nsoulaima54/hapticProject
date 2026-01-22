using UnityEngine;
using Bhaptics.SDK2;

public class HapticTestPanel : MonoBehaviour
{
    public void TestLeftHand()
    {
        BhapticsLibrary.Play("LeftHand");
    }

    public void TestRightHand()
    {
        BhapticsLibrary.Play("RightHand");
    }

    public void TestSuit()
    {
        BhapticsLibrary.Play("Vest");
    }
}