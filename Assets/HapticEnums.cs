using System.Collections.Generic;
using UnityEngine;

public enum InteractionObjectType
{
    WorldObject,
    UI
}

public enum InteractionEventType
{
    // World object events
    Grab,
    Release,
    Snap,
    OnTriggerEnter,
    OnTriggerStay,
    OnTriggerExit,
    OnCollisionEnter,
    OnCollisionStay,
    OnCollisionExit,
    Hold,
    // UI events
    UIButtonClick,
    UIButtonDown,
    UIButtonUp,
    UIPointerEnter,
    UIPointerExit,
    UISelect,
    UIDeselect
}

[System.Serializable]
public class EventHapticMapping
{
    public InteractionEventType EventType;
    public string PatternName;
    public float intensity = 1f;
    public float Duration = 0.2f;

    // Default constructor
    public EventHapticMapping()
    {
        EventType = InteractionEventType.Grab;
        PatternName = "default";
        intensity = 1f;
        Duration = 0.2f;
    }

    // Constructor with parameters
    public EventHapticMapping(InteractionEventType eventType, string pattern, float intensity = 1f, float duration = 0.2f)
    {
        EventType = eventType;
        PatternName = pattern;
        this.intensity = intensity;
        Duration = duration;
    }
}

[System.Serializable]
public class InteractionHapticBinding
{
    public string DisplayName;
    public GameObject TargetObject;
    public InteractionObjectType ObjectType;
    public List<EventHapticMapping> EventMappings = new List<EventHapticMapping>();

    // Default constructor
    public InteractionHapticBinding()
    {
        DisplayName = "New Binding";
        ObjectType = InteractionObjectType.WorldObject;
    }

    // Constructor with parameters
    public InteractionHapticBinding(GameObject target, InteractionObjectType type)
    {
        TargetObject = target;
        ObjectType = type;
        DisplayName = target != null ? target.name : "Unnamed Binding";
    }
}