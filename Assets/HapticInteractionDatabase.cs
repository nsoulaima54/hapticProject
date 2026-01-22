using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "HapticInteractionDatabase", menuName = "bHaptics/Haptic Interaction Database")]
public class HapticInteractionDatabase : ScriptableObject
{
    public List<InteractionHapticBinding> Bindings = new List<InteractionHapticBinding>();

    // Check if object exists in database
    public bool ContainsObject(GameObject obj)
    {
        if (obj == null) return false;

        foreach (var binding in Bindings)
        {
            if (binding.TargetObject == obj)
            {
                return true;
            }
        }
        return false;
    }

    // Find binding for specific object
    public InteractionHapticBinding FindBindingForObject(GameObject obj)
    {
        foreach (var binding in Bindings)
        {
            if (binding.TargetObject == obj)
            {
                return binding;
            }
        }
        return null;
    }

    // Add or update binding
    public void AddOrUpdateBinding(InteractionHapticBinding newBinding)
    {
        for (int i = 0; i < Bindings.Count; i++)
        {
            if (Bindings[i].TargetObject == newBinding.TargetObject)
            {
                Bindings[i] = newBinding;
                return;
            }
        }

        Bindings.Add(newBinding);
    }

    // Remove binding for object
    public void RemoveBinding(GameObject obj)
    {
        for (int i = Bindings.Count - 1; i >= 0; i--)
        {
            if (Bindings[i].TargetObject == obj)
            {
                Bindings.RemoveAt(i);
                return;
            }
        }
    }

    // Get bindings by type
    public List<InteractionHapticBinding> GetBindingsByType(InteractionObjectType type)
    {
        List<InteractionHapticBinding> result = new List<InteractionHapticBinding>();

        foreach (var binding in Bindings)
        {
            if (binding.ObjectType == type)
            {
                result.Add(binding);
            }
        }

        return result;
    }
}