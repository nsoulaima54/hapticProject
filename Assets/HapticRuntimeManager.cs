using Bhaptics.SDK2;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HapticRuntimeManager : MonoBehaviour
{
    public static HapticRuntimeManager Instance { get; private set; }

    [Header("Database Configuration")]
    public HapticInteractionDatabase hapticDatabase;

    [Header("Debug Settings")]
    public bool logEvents = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (hapticDatabase == null)
        {
            Debug.LogWarning("HapticRuntimeManager: No database assigned! Haptics will not work.");
        }
        else
        {
            Debug.Log($"? HapticRuntimeManager initialized with {hapticDatabase.Bindings.Count} bindings");
        }
    }

    // This is the MAIN method that connects events to patterns
    public void OnInteractionEvent(GameObject targetObject, InteractionEventType eventType)
    {
        if (targetObject == null || hapticDatabase == null)
        {
            if (logEvents) Debug.LogWarning($"HapticRuntimeManager: Invalid parameters - object:{targetObject}, database:{hapticDatabase}");
            return;
        }

        // Find binding for this object
        var binding = hapticDatabase.Bindings.FirstOrDefault(b =>
            b != null && b.TargetObject == targetObject);

        if (binding == null)
        {
            if (logEvents) Debug.LogWarning($"? No binding found for object: {targetObject.name}");
            return;
        }

        // Find event mapping for this event type
        var mapping = binding.EventMappings.FirstOrDefault(m =>
            m != null && m.EventType == eventType);

        if (mapping == null)
        {
            if (logEvents) Debug.LogWarning($"? No mapping found for event: {eventType} on {targetObject.name}");
            return;
        }

        // Play the pattern
        PlayPattern(mapping);

        if (logEvents)
        {
            Debug.Log($"?? HAPTIC TRIGGERED: {targetObject.name} ? {eventType} ? Pattern: {mapping.PatternName} " +
                     $"(Intensity: {mapping.intensity * 100}%, Duration: {mapping.Duration}s)");
        }
    }

    private void PlayPattern(EventHapticMapping mapping)
    {
        if (string.IsNullOrEmpty(mapping.PatternName))
        {
            if (logEvents) Debug.LogWarning("Pattern name is empty!");
            return;
        }

        // CRITICAL: Call Bhaptics SDK to play the pattern
        // Make sure Bhaptics SDK is properly imported
        BhapticsLibrary.PlayParam(mapping.PatternName, mapping.intensity, mapping.Duration, 0f, 0f);
    }

    // Helper method for manual triggering
    public void TriggerHaptic(GameObject obj, InteractionEventType eventType)
    {
        OnInteractionEvent(obj, eventType);
    }

    public void StopAll()
    {
        BhapticsLibrary.StopAll();
    }
}