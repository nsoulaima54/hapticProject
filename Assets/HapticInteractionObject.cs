using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class HapticInteractionObject : MonoBehaviour
{
    [Header("Haptic Object Settings")]
    [Tooltip("Display name in database (uses GameObject name if empty)")]
    public string displayName = "";

    [Header("Detection Settings")]
    [Tooltip("Which tags should trigger haptic events")]
    public string[] triggerTags = { "Hands", "Suite", "Finger" };

    [Tooltip("Should we check parent objects for tags too?")]
    public bool checkParentTags = true;

    [Header("Auto Configuration")]
    [Tooltip("Automatically add a Collider if missing")]
    public bool addColliderIfMissing = true;

    [Tooltip("Make the collider a trigger (for finger detection)")]
    public bool makeTrigger = true;

    [Header("Event Settings")]
    [Tooltip("Enable collision events (OnCollisionEnter/Stay/Exit)")]
    public bool useCollisionEvents = true;

    [Tooltip("Enable trigger events (OnTriggerEnter/Stay/Exit)")]
    public bool useTriggerEvents = true;

    [Tooltip("Enable grab events (call OnGrab() manually)")]
    public bool useGrabEvents = true;

    [Header("Debug")]
    [Tooltip("Show debug messages in Console")]
    public bool showDebug = true;

    private void Start()
    {
        // Auto-configure collider if needed
        if (addColliderIfMissing && GetComponent<Collider>() == null)
        {
            var collider = gameObject.AddComponent<BoxCollider>();
            if (makeTrigger)
                collider.isTrigger = true;

            if (showDebug)
                Debug.Log($"?? Added collider to {gameObject.name} for haptic interactions");
        }

        // Set display name if empty
        if (string.IsNullOrEmpty(displayName))
            displayName = gameObject.name;

        if (showDebug)
            Debug.Log($"? HapticInteractionObject ready: {gameObject.name} (Listening for tags: {string.Join(", ", triggerTags)})");
    }

    // ========== COLLISION EVENTS (Physical collisions) ==========
    private void OnCollisionEnter(Collision collision)
    {
        if (useCollisionEvents)
            CheckForValidCollision(collision.collider, InteractionEventType.OnCollisionEnter);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (useCollisionEvents)
            CheckForValidCollision(collision.collider, InteractionEventType.OnCollisionStay);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (useCollisionEvents)
            CheckForValidCollision(collision.collider, InteractionEventType.OnCollisionExit);
    }

    // ========== TRIGGER EVENTS (Non-physical collisions) ==========
    private void OnTriggerEnter(Collider other)
    {
        if (useTriggerEvents)
            CheckForValidCollision(other, InteractionEventType.OnTriggerEnter);
    }

    private void OnTriggerStay(Collider other)
    {
        if (useTriggerEvents)
            CheckForValidCollision(other, InteractionEventType.OnTriggerStay);
    }

    private void OnTriggerExit(Collider other)
    {
        if (useTriggerEvents)
            CheckForValidCollision(other, InteractionEventType.OnTriggerExit);
    }

    // ========== COLLISION DETECTION LOGIC ==========
    private void CheckForValidCollision(Collider collider, InteractionEventType eventType)
    {
        if (collider == null) return;

        // Check if this collider has one of our trigger tags
        bool isValid = HasValidTag(collider.gameObject);

        if (isValid)
        {
            if (showDebug)
                Debug.Log($"?? {gameObject.name} touched by {collider.gameObject.name} (Tag: {collider.tag}) - Event: {eventType}");

            // Send event to runtime manager
            if (HapticRuntimeManager.Instance != null)
            {
                HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, eventType);
            }
            else if (showDebug)
            {
                Debug.LogError($"? HapticRuntimeManager.Instance is null! " +
                             $"Add a HapticRuntimeManager GameObject to your scene!");
            }
        }
    }

    private bool HasValidTag(GameObject obj)
    {
        if (obj == null) return false;

        // Check the object's tag
        foreach (string validTag in triggerTags)
        {
            if (obj.CompareTag(validTag))
                return true;
        }

        // Optionally check parent tags
        if (checkParentTags && obj.transform.parent != null)
        {
            return HasValidTag(obj.transform.parent.gameObject);
        }

        return false;
    }

    // ========== MANUAL EVENT TRIGGERS (for scripting) ==========
    public void OnGrab()
    {
        if (useGrabEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.Grab);
        }
    }

    public void OnRelease()
    {
        if (useGrabEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.Release);
        }
    }

    public void OnSnap()
    {
        if (useGrabEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.Snap);
        }
    }

    public void OnHold()
    {
        if (useGrabEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.Hold);
        }
    }

    // ========== EDITOR UTILITIES ==========
#if UNITY_EDITOR
    [ContextMenu("Test Haptic: Trigger Enter")]
    private void TestTriggerEnter()
    {
        if (Application.isPlaying && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.OnTriggerEnter);
            Debug.Log($"?? Test: Trigger Enter on {gameObject.name}");
        }
    }

    [ContextMenu("Test Haptic: Grab")]
    private void TestGrab()
    {
        if (Application.isPlaying && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.Grab);
            Debug.Log($"?? Test: Grab on {gameObject.name}");
        }
    }
#endif
}