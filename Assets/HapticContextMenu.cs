#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class HapticContextMenu
{
    private static HapticInteractionDatabase GetOrCreateDefaultDatabase()
    {
        // Try to find existing database
        string[] guids = AssetDatabase.FindAssets("t:HapticInteractionDatabase");

        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            HapticInteractionDatabase db = AssetDatabase.LoadAssetAtPath<HapticInteractionDatabase>(path);
            if (db != null)
            {
                return db;
            }
        }

        // Create default database
        string defaultPath = "Assets/Haptics/HapticInteractionDatabase.asset";

        // Create directory if it doesn't exist
        string directory = Path.GetDirectoryName(defaultPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        HapticInteractionDatabase newDatabase = ScriptableObject.CreateInstance<HapticInteractionDatabase>();
        AssetDatabase.CreateAsset(newDatabase, defaultPath);
        AssetDatabase.SaveAssets();

        Debug.Log($"Created new database at: {defaultPath}");
        return newDatabase;
    }

    [MenuItem("GameObject/Haptics/Add 3D Haptics", false, 0)]
    static void Add3DHaptics(MenuCommand menuCommand)
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null) return;

        // Add component
        if (selected.GetComponent<HapticInteractionObject>() == null)
        {
            selected.AddComponent<HapticInteractionObject>();
        }

        // Auto-add to database
        var database = GetOrCreateDefaultDatabase();
        if (database != null && !database.ContainsObject(selected))
        {
            var binding = new InteractionHapticBinding(selected, InteractionObjectType.WorldObject);
            binding.DisplayName = selected.name;

            // Add default grab event
            binding.EventMappings.Add(new EventHapticMapping(
                InteractionEventType.Grab,
                "heat_left",  // Changed from "grab" to "heat_left"
                0.8f,
                0.3f));

            // Add default trigger event
            binding.EventMappings.Add(new EventHapticMapping(
                InteractionEventType.OnTriggerEnter,
                "left_palm",
                0.6f,
                0.2f));

            database.Bindings.Add(binding);
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();

            Debug.Log($"✅ Added {selected.name} to haptic database with default events!");
        }
        else if (database != null && database.ContainsObject(selected))
        {
            Debug.Log($"⚠️ {selected.name} is already in the database!");
        }
    }

    [MenuItem("GameObject/Haptics/Add UI Haptics", false, 0)]
    static void AddUIHaptics(MenuCommand menuCommand)
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null) return;

        if (selected.GetComponent<HapticUIHaptics>() == null)
        {
            selected.AddComponent<HapticUIHaptics>();
        }

        // Auto-add to database
        var database = GetOrCreateDefaultDatabase();
        if (database != null && !database.ContainsObject(selected))
        {
            var binding = new InteractionHapticBinding(selected, InteractionObjectType.UI);
            binding.DisplayName = selected.name;

            // Add default click event
            binding.EventMappings.Add(new EventHapticMapping(
                InteractionEventType.UIButtonClick,
                "click",
                0.6f,
                0.2f));

            database.Bindings.Add(binding);
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();

            Debug.Log($"✅ Added UI {selected.name} to haptic database with default click event");
        }
    }

    [MenuItem("GameObject/Haptics/Open Database Editor", false, 20)]
    static void OpenDatabaseEditor()
    {
        SimpleHapticDatabaseEditor.ShowWindow();
    }

    [MenuItem("GameObject/Haptics/Add Haptic Runtime Manager", false, 30)]
    static void AddRuntimeManager()
    {
        // Check if manager already exists
        var existingManager = Object.FindObjectOfType<HapticRuntimeManager>();
        if (existingManager != null)
        {
            Debug.Log("⚠️ HapticRuntimeManager already exists in scene!");
            Selection.activeGameObject = existingManager.gameObject;
            return;
        }

        // Create new manager
        GameObject managerObj = new GameObject("HapticRuntimeManager");
        HapticRuntimeManager manager = managerObj.AddComponent<HapticRuntimeManager>();

        // Auto-assign default database
        var database = GetOrCreateDefaultDatabase();
        if (database != null)
        {
            manager.hapticDatabase = database;
            Debug.Log($"✅ Added HapticRuntimeManager with database: {AssetDatabase.GetAssetPath(database)}");
        }
        else
        {
            Debug.LogWarning("⚠️ Could not find or create haptic database");
        }

        // Select the new manager
        Selection.activeGameObject = managerObj;
    }

    [MenuItem("GameObject/Haptics/Quick Setup", false, 40)]
    static void QuickSetup()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            Debug.LogWarning("Please select a GameObject first!");
            return;
        }

        // Determine if it's UI or 3D
        bool isUI = selected.GetComponent<RectTransform>() != null;

        if (isUI)
        {
            AddUIHaptics(new MenuCommand(selected));
        }
        else
        {
            Add3DHaptics(new MenuCommand(selected));
        }

        // Also add runtime manager if none exists
        if (Object.FindObjectOfType<HapticRuntimeManager>() == null)
        {
            AddRuntimeManager();
        }

        Debug.Log($"✅ Quick setup complete for {selected.name}!");
    }
}
#endif