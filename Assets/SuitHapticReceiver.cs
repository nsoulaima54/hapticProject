using UnityEngine;
using Bhaptics.SDK2;

public class SuitHapticReceiver : MonoBehaviour
{
    [Tooltip("Tags that can trigger haptics")]
    public string[] triggerTags = { "Knife" };

    private void OnTriggerEnter(Collider other)
    {
        if (HasMatchingTag(other.transform))
        {
            Debug.Log($"[SuitHaptics] Knife entered: {other.name}");
            BhapticsLibrary.Play("objectimpact");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (HasMatchingTag(other.transform))
        {
            Debug.Log($"[SuitHaptics] Knife inside suit zone: {other.name}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (HasMatchingTag(other.transform))
        {
            Debug.Log($"[SuitHaptics] Knife exited: {other.name}");
        }
    }

    private bool HasMatchingTag(Transform t)
    {
        foreach (var tr in t.GetComponentsInParent<Transform>())
        {
            foreach (var tag in triggerTags)
                if (tr.CompareTag(tag))
                    return true;
        }
        return false;
    }
}
