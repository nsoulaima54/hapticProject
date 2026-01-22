using UnityEngine;

public class KnifeGrabState : MonoBehaviour
{
    public bool IsGrabbed { get; private set; }

    // Call these from the Interactable's events in the Inspector
    public void OnGrabbed() => IsGrabbed = true;
    public void OnReleased() => IsGrabbed = false;
}
