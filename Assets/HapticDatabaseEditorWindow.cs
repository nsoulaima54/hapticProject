#if UNITY_EDITOR
using Bhaptics.SDK2;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class SimpleHapticDatabaseEditor : EditorWindow
{
    private HapticInteractionDatabase database;
    private Vector2 scrollPos;
    private InteractionHapticBinding selectedBinding;
    private int selectedBindingIndex = -1;

    // Filter and search
    private InteractionObjectType filterType = InteractionObjectType.WorldObject;
    private bool showAllTypes = true;
    private string searchString = "";

    // UI States
    private PatternCreationMode patternMode = PatternCreationMode.Static;
    private Vector2 patternBrowserScroll;
    private Vector2 bindingDetailsScroll;
    private Vector2 bindingsListScroll;

    // Custom pattern creation
    private CustomPatternEditorData newPattern = new CustomPatternEditorData();
    private bool showPatternCreator = false;
    private Vector2 customPatternScroll;

    // Colors
    private Color uiTypeColor = new Color(0.2f, 0.5f, 0.8f, 1f);
    private Color worldTypeColor = new Color(0.2f, 0.7f, 0.3f, 1f);
    private Color selectedColor = new Color(0.1f, 0.4f, 0.8f, 0.2f);
    private Color staticPatternColor = new Color(0.9f, 0.6f, 0.2f, 1f);
    private Color dynamicPatternColor = new Color(0.5f, 0.3f, 0.9f, 1f);

    // Scene Manager
    private bool showSceneManager = false;
    private Vector2 sceneManagerScroll;
    private List<SceneHapticObject> sceneObjects = new List<SceneHapticObject>();
    private bool showUIObjectsInScene = true;
    private bool show3DObjectsInScene = true;

    // Pattern categories
    private enum PatternCreationMode
    {
        Static,
        Dynamic
    }

    // Scene Object info
    private class SceneHapticObject
    {
        public GameObject gameObject;
        public MonoBehaviour component;
        public bool isUI;
        public bool inDatabase;
        public bool isEnabled;
        public InteractionHapticBinding binding;
    }

    // Add this method to detect if an object is UI or 3D
    bool IsUIObject(GameObject obj)
    {
        if (obj == null) return false;

        // Check if it has any UI components
        bool hasUIComponent =
            obj.GetComponent<Button>() != null ||
            obj.GetComponent<Toggle>() != null ||
            obj.GetComponent<Slider>() != null ||
            obj.GetComponent<Dropdown>() != null ||
            obj.GetComponent<InputField>() != null ||
            obj.GetComponent<Scrollbar>() != null ||
            obj.GetComponent<ScrollRect>() != null ||
            obj.GetComponent<Selectable>() != null ||
            obj.GetComponent<Graphic>() != null ||
            obj.GetComponent<Canvas>() != null ||
            obj.GetComponent<CanvasRenderer>() != null;

        return hasUIComponent;
    }

    // Event lists
    private static readonly InteractionEventType[] worldObjectEvents = {
        InteractionEventType.Grab,
        InteractionEventType.Release,
        InteractionEventType.Snap,
        InteractionEventType.OnTriggerEnter,
        InteractionEventType.OnTriggerStay,
        InteractionEventType.OnTriggerExit,
        InteractionEventType.OnCollisionEnter,
        InteractionEventType.OnCollisionStay,
        InteractionEventType.OnCollisionExit,
        InteractionEventType.Hold
    };

    private static readonly InteractionEventType[] uiEvents = {
        InteractionEventType.UIButtonClick,
        InteractionEventType.UIButtonDown,
        InteractionEventType.UIButtonUp,
        InteractionEventType.UIPointerEnter,
        InteractionEventType.UIPointerExit,
        InteractionEventType.UISelect,
        InteractionEventType.UIDeselect
    };

    // Static pattern database
    private static readonly Dictionary<string, List<PatternDefinition>> staticPatternDatabase = new Dictionary<string, List<PatternDefinition>>()
    {
        {
            "Kitchen Patterns", new List<PatternDefinition>
            {
                new PatternDefinition("Cracking Eggs", "cracking_eggs", 0.8f, 0.8f),
                new PatternDefinition("Mixer Vibration", "mixer_vibration", 0.7f, 1.2f),
                new PatternDefinition("Heat Right", "heat_right", 0.9f, 0.5f),
                new PatternDefinition("Heat Left", "heat_left", 0.9f, 0.5f),
                new PatternDefinition("Slicing Apple", "slicing_apple", 0.6f, 0.3f)
            }
        },
        {
            "Hand Patterns", new List<PatternDefinition>
            {
                new PatternDefinition("Left Thumb", "left_thumb", 0.5f, 0.2f),
                new PatternDefinition("Left Index", "left_index", 0.5f, 0.2f),
                new PatternDefinition("Left Middle", "left_middle", 0.5f, 0.2f),
                new PatternDefinition("Left Ring", "left_ring", 0.5f, 0.2f),
                new PatternDefinition("Left Pinky", "left_pinky", 0.5f, 0.2f),
                new PatternDefinition("Left Palm", "left_palm", 0.5f, 0.2f),
                new PatternDefinition("Right Thumb", "right_thumb", 0.5f, 0.2f),
                new PatternDefinition("Right Index", "right_index", 0.5f, 0.2f),
                new PatternDefinition("Right Middle", "right_middle", 0.5f, 0.2f),
                new PatternDefinition("Right Ring", "right_ring", 0.5f, 0.2f),
                new PatternDefinition("Right Pinky", "right_pinky", 0.5f, 0.2f),
                new PatternDefinition("Right Palm", "right_palm", 0.5f, 0.2f)
            }
        },
        {
            "Suit Patterns", new List<PatternDefinition>
            {
                new PatternDefinition("Front Left Up", "suit_front_left_up", 0.5f, 0.2f),
                new PatternDefinition("Front Left Down", "suit_front_left_down", 0.5f, 0.2f),
                new PatternDefinition("Front Right Up", "suit_front_right_up", 0.5f, 0.2f),
                new PatternDefinition("Front Right Down", "suit_front_right_down", 0.5f, 0.2f),
                new PatternDefinition("Back Left Up", "suit_back_left_up", 0.5f, 0.2f),
                new PatternDefinition("Back Left Down", "suit_back_left_down", 0.5f, 0.2f),
                new PatternDefinition("Back Right Up", "suit_back_right_up", 0.5f, 0.2f),
                new PatternDefinition("Back Right Down", "suit_back_right_down", 0.5f, 0.2f)
            }
        },
        {
            "Basic Patterns", new List<PatternDefinition>
            {
                new PatternDefinition("Grab", "grab", 0.8f, 0.3f),
                new PatternDefinition("Release", "release", 0.4f, 0.2f),
                new PatternDefinition("Click", "click", 0.5f, 0.1f),
                new PatternDefinition("Hover", "hover", 0.3f, 0.4f),
                new PatternDefinition("Collision", "collision", 0.9f, 0.3f),
                new PatternDefinition("Trigger", "trigger", 0.7f, 0.2f)
            }
        }
    };

    [MenuItem("Tools/bHaptics/Scene and Database Editor")]
    public static void ShowWindow()
    {
        GetWindow<SimpleHapticDatabaseEditor>("Haptic Database Editor");
    }

    private void OnEnable()
    {
        minSize = new Vector2(1000, 700);
        EditorApplication.update += OnEditorUpdate;
    }

    private void OnDisable()
    {
        EditorApplication.update -= OnEditorUpdate;
        StopAllHapticPatterns();
    }

    void OnEditorUpdate()
    {
        if (currentlyPlayingPatterns.Count > 0 && !Application.isPlaying)
        {
            currentlyPlayingPatterns.Clear();
        }
    }

    void OnGUI()
    {
        // Header with tabs
        DrawHeader();

        EditorGUILayout.Space(10);

        // Database selection
        DrawDatabaseSection();

        if (database == null)
        {
            DrawEmptyState();
            return;
        }

        EditorGUILayout.Space(10);

        // Main content
        if (!showSceneManager)
        {
            DrawDatabaseEditor();
        }
        else
        {
            DrawSceneManager();
        }
    }

    void DrawHeader()
    {
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.BeginHorizontal();

        // Title
        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
        titleStyle.fontSize = 20;
        titleStyle.normal.textColor = new Color(0.2f, 0.5f, 0.8f);
        GUILayout.Label(" Haptic Database Editor", titleStyle, GUILayout.Height(30));

        GUILayout.FlexibleSpace();

        // Tabs
        GUI.backgroundColor = showSceneManager ? Color.white : new Color(0.2f, 0.5f, 0.8f);
        if (GUILayout.Button(" Database", GUILayout.Width(120), GUILayout.Height(30)))
        {
            showSceneManager = false;
        }
        GUI.backgroundColor = showSceneManager ? new Color(0.2f, 0.5f, 0.8f) : Color.white;
        if (GUILayout.Button(" Scene Manager", GUILayout.Width(120), GUILayout.Height(30)))
        {
            showSceneManager = true;
            RefreshSceneObjects();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(20);

        // Quick actions
        if (GUILayout.Button("📤 Export", GUILayout.Width(100), GUILayout.Height(30)))
        {
            ExportToJson();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    void DrawDatabaseEditor()
    {
        // Main content area with scroll
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, false, false,
            GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        EditorGUILayout.BeginHorizontal(GUILayout.ExpandHeight(true));

        // Left panel: Bindings list
        DrawBindingsPanel();

        // Right panel: Binding details
        DrawDetailsPanel();

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndScrollView();
    }

    void DrawDatabaseSection()
    {
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.BeginHorizontal();

        // Database field
        EditorGUILayout.LabelField("Database:", GUILayout.Width(70));
        HapticInteractionDatabase newDatabase = (HapticInteractionDatabase)EditorGUILayout.ObjectField(
            database, typeof(HapticInteractionDatabase), false, GUILayout.ExpandWidth(true));

        if (newDatabase != database)
        {
            database = newDatabase;
            selectedBinding = null;
            selectedBindingIndex = -1;
        }

        // Action buttons
        if (GUILayout.Button("New", GUILayout.Width(60), GUILayout.Height(25)))
        {
            CreateDatabase();
        }

        if (GUILayout.Button("Save", GUILayout.Width(60), GUILayout.Height(25)))
        {
            SaveDatabase();
        }

        if (GUILayout.Button(" Scan Scene", GUILayout.Width(90), GUILayout.Height(25)))
        {
            ScanSceneForHapticObjects();
        }

        EditorGUILayout.EndHorizontal();

        if (database != null)
        {
            EditorGUILayout.Space(5);

            // Stats
            EditorGUILayout.BeginHorizontal();
            int worldObjects = database.Bindings.Count(b => b.ObjectType == InteractionObjectType.WorldObject);
            int uiObjects = database.Bindings.Count(b => b.ObjectType == InteractionObjectType.UI);
            int totalEvents = database.Bindings.Sum(b => b.EventMappings.Count);

            EditorGUILayout.LabelField($" Bindings: {database.Bindings.Count}", EditorStyles.miniLabel);
            GUILayout.Space(10);
            EditorGUILayout.LabelField($" 3D: {worldObjects}", EditorStyles.miniLabel);
            GUILayout.Space(10);
            EditorGUILayout.LabelField($" UI: {uiObjects}", EditorStyles.miniLabel);
            GUILayout.Space(10);
            EditorGUILayout.LabelField($" Events: {totalEvents}", EditorStyles.miniLabel);

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();
    }

    void DrawEmptyState()
    {
        EditorGUILayout.BeginVertical(GUILayout.ExpandHeight(true));
        EditorGUILayout.Space(100);

        GUIStyle messageStyle = new GUIStyle(EditorStyles.wordWrappedLabel);
        messageStyle.fontSize = 16;
        messageStyle.alignment = TextAnchor.MiddleCenter;
        messageStyle.normal.textColor = new Color(0.5f, 0.5f, 0.5f);

        EditorGUILayout.LabelField("No Database Selected", messageStyle);

        EditorGUILayout.Space(10);

        GUIStyle hintStyle = new GUIStyle(EditorStyles.centeredGreyMiniLabel);
        hintStyle.fontSize = 12;
        EditorGUILayout.LabelField("Create a new database or load an existing one", hintStyle);

        EditorGUILayout.Space(30);

        EditorGUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Create New Database", GUILayout.Width(200), GUILayout.Height(40)))
        {
            CreateDatabase();
        }

        GUILayout.Space(20);

        if (GUILayout.Button("Find Database", GUILayout.Width(150), GUILayout.Height(40)))
        {
            FindDatabaseInProject();
        }

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    void DrawBindingsPanel()
    {
        EditorGUILayout.BeginVertical("box", GUILayout.Width(350));

        // Panel header
        EditorGUILayout.BeginHorizontal();

        GUIStyle panelTitleStyle = new GUIStyle(EditorStyles.boldLabel);
        panelTitleStyle.fontSize = 14;
        EditorGUILayout.LabelField("Bindings", panelTitleStyle);

        GUILayout.FlexibleSpace();

        EditorGUILayout.LabelField($"({GetFilteredBindings().Count})", EditorStyles.miniLabel);

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Search and filter
        DrawBindingsFilter();

        EditorGUILayout.Space(10);

        // Add binding button
        if (GUILayout.Button("+ Add New Binding", GUILayout.Height(35)))
        {
            AddNewBinding();
        }

        EditorGUILayout.Space(10);

        // Bindings list with FIXED scroll
        bindingsListScroll = EditorGUILayout.BeginScrollView(bindingsListScroll, GUILayout.Height(400));

        if (GetFilteredBindings().Count == 0)
        {
            DrawEmptyBindingsState();
        }
        else
        {
            DrawBindingsList();
        }

        EditorGUILayout.EndScrollView();

        // Save button for bindings
        EditorGUILayout.Space(10);
        if (GUILayout.Button("💾 Save All Bindings", GUILayout.Height(30)))
        {
            SaveDatabase();
            EditorUtility.DisplayDialog("Saved", "All bindings have been saved to the database.", "OK");
        }

        EditorGUILayout.EndVertical();
    }

    void DrawBindingsFilter()
    {
        EditorGUILayout.BeginVertical("box");

        // Search
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("🔍", GUILayout.Width(20));
        searchString = EditorGUILayout.TextField(searchString, GUI.skin.FindStyle("SearchTextField"));

        if (GUILayout.Button("", GUI.skin.FindStyle("SearchCancelButton"), GUILayout.Width(20)))
        {
            searchString = "";
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(5);

        // Filter buttons
        EditorGUILayout.BeginHorizontal();

        GUIStyle filterButtonStyle = new GUIStyle(EditorStyles.miniButton);
        filterButtonStyle.fontSize = 11;

        if (GUILayout.Button("ALL", showAllTypes ? filterButtonStyle : EditorStyles.miniButtonLeft, GUILayout.Height(22)))
        {
            showAllTypes = true;
        }

        GUI.color = worldTypeColor;
        if (GUILayout.Button("3D", !showAllTypes && filterType == InteractionObjectType.WorldObject ?
            filterButtonStyle : EditorStyles.miniButtonMid, GUILayout.Height(22)))
        {
            showAllTypes = false;
            filterType = InteractionObjectType.WorldObject;
        }

        GUI.color = uiTypeColor;
        if (GUILayout.Button("UI", !showAllTypes && filterType == InteractionObjectType.UI ?
            filterButtonStyle : EditorStyles.miniButtonRight, GUILayout.Height(22)))
        {
            showAllTypes = false;
            filterType = InteractionObjectType.UI;
        }

        GUI.color = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    void DrawBindingsList()
    {
        List<InteractionHapticBinding> filteredBindings = GetFilteredBindings();

        foreach (var binding in filteredBindings)
        {
            int originalIndex = database.Bindings.IndexOf(binding);
            DrawBindingCard(binding, originalIndex);
            EditorGUILayout.Space(5);
        }
    }

    void DrawBindingCard(InteractionHapticBinding binding, int originalIndex)
    {
        bool isSelected = (selectedBinding == binding);

        // Card background
        Rect cardRect = EditorGUILayout.BeginVertical("box");

        if (isSelected)
        {
            GUI.backgroundColor = selectedColor;
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUI.backgroundColor = Color.white;
        }

        EditorGUILayout.BeginHorizontal(GUILayout.Height(60));

        // Selection area
        Rect selectArea = GUILayoutUtility.GetRect(40, 60, GUILayout.Width(40));
        if (GUI.Button(selectArea, isSelected ? "✓" : "○"))
        {
            selectedBinding = binding;
            selectedBindingIndex = originalIndex;
            GUI.FocusControl(null);
        }

        // Content
        EditorGUILayout.BeginVertical();

        // Name
        GUIStyle nameStyle = new GUIStyle(EditorStyles.boldLabel);
        nameStyle.fontSize = 12;

        string displayName = string.IsNullOrEmpty(binding.DisplayName) ?
            (binding.TargetObject != null ? binding.TargetObject.name : "Unnamed") :
            binding.DisplayName;

        EditorGUILayout.LabelField(displayName, nameStyle);

        // Info
        EditorGUILayout.BeginHorizontal();

        // Type indicator
        GUIStyle typeStyle = new GUIStyle(EditorStyles.miniLabel);
        typeStyle.padding = new RectOffset(6, 6, 2, 2);

        if (binding.ObjectType == InteractionObjectType.WorldObject)
        {
            GUI.color = worldTypeColor;
            GUILayout.Label("3D", typeStyle);
        }
        else
        {
            GUI.color = uiTypeColor;
            GUILayout.Label("UI", typeStyle);
        }
        GUI.color = Color.white;

        GUILayout.Space(10);

        // Events count
        EditorGUILayout.LabelField($"{binding.EventMappings.Count} events", EditorStyles.miniLabel);

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();

        GUILayout.FlexibleSpace();

        // Quick actions - ADD UPDATE BUTTON HERE
        EditorGUILayout.BeginVertical(GUILayout.Width(60));

       

        // Context menu button
        if (GUILayout.Button("...", GUILayout.Width(20), GUILayout.Height(20)))
        {
            ShowBindingContextMenu(binding, originalIndex);
        }

        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        // Add subtle hover effect
        if (Event.current.type == EventType.Repaint)
        {
            if (cardRect.Contains(Event.current.mousePosition))
            {
                EditorGUI.DrawRect(cardRect, new Color(0.5f, 0.5f, 0.5f, 0.1f));
            }
        }
    }

    void DrawEmptyBindingsState()
    {
        EditorGUILayout.BeginVertical(GUILayout.ExpandHeight(true));
        EditorGUILayout.Space(50);

        GUIStyle messageStyle = new GUIStyle(EditorStyles.wordWrappedLabel);
        messageStyle.fontSize = 12;
        messageStyle.alignment = TextAnchor.MiddleCenter;
        messageStyle.normal.textColor = new Color(0.5f, 0.5f, 0.5f);

        if (!string.IsNullOrEmpty(searchString))
        {
            EditorGUILayout.LabelField($"No bindings match '{searchString}'", messageStyle);
        }
        else
        {
            EditorGUILayout.LabelField("No bindings in database", messageStyle);
            EditorGUILayout.LabelField("Add your first binding to get started", EditorStyles.centeredGreyMiniLabel);
        }

        EditorGUILayout.EndVertical();
    }

    void ShowBindingContextMenu(InteractionHapticBinding binding, int index)
    {
        GenericMenu menu = new GenericMenu();

        // Add the new Update option
        menu.AddItem(new GUIContent(" Update Binding"), false, () => UpdateBinding(binding));
        menu.AddItem(new GUIContent("Duplicate"), false, () => DuplicateBinding(binding));

        //if (Application.isPlaying)
        //{
        //    menu.AddItem(new GUIContent("▶ Test Events (Play Mode Only)"), false, () => TestBindingEvents(binding));
        //    menu.AddItem(new GUIContent("⏹ Stop All Haptics"), false, () =>
        //    {
        //        BhapticsLibrary.StopAll();
        //        Debug.Log("Stopped all haptic patterns");
        //    });
        //}
        //else
        //{
        //    menu.AddDisabledItem(new GUIContent("▶ Test Events (Enter Play Mode)"));
        //}

        menu.AddSeparator("");
        menu.AddItem(new GUIContent("Delete"), false, () => DeleteBinding(binding, index));
        menu.ShowAsContext();
    }

    void DrawDetailsPanel()
    {
        EditorGUILayout.BeginVertical("box", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        if (selectedBinding == null)
        {
            DrawNoSelectionState();
        }
        else
        {
            bindingDetailsScroll = EditorGUILayout.BeginScrollView(bindingDetailsScroll, false, false);

            // Header
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Binding Details", EditorStyles.boldLabel);

            GUILayout.FlexibleSpace();

            // Test button
            if (GUILayout.Button("▶ Test", GUILayout.Width(80), GUILayout.Height(25)))
            {
                TestBindingEvents(selectedBinding);
            }

            // Stop button
            if (GUILayout.Button("⏹ Stop", GUILayout.Width(80), GUILayout.Height(25)))
            {
                if (Application.isPlaying)
                {
                    BhapticsLibrary.StopAll();
                    Debug.Log("Stopped all haptic patterns");
                }
            }

           

            // Save button for this binding
            if (GUILayout.Button("Save", GUILayout.Width(80), GUILayout.Height(25)))
            {
                EditorUtility.SetDirty(database);
                AssetDatabase.SaveAssets();
                Debug.Log($"Saved binding: {selectedBinding.DisplayName}");
            }

            // Duplicate button
            if (GUILayout.Button("Duplicate", GUILayout.Width(80), GUILayout.Height(25)))
            {
                DuplicateBinding(selectedBinding);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(20);

            // Basic Info
            DrawBasicInfoSection();

            EditorGUILayout.Space(20);

            // Event Mappings
            DrawEventMappingsSection();

            EditorGUILayout.EndScrollView();
        }

        EditorGUILayout.EndVertical();
    }

    void DrawNoSelectionState()
    {
        EditorGUILayout.BeginVertical(GUILayout.ExpandHeight(true));
        EditorGUILayout.Space(150);

        GUIStyle messageStyle = new GUIStyle(EditorStyles.wordWrappedLabel);
        messageStyle.fontSize = 14;
        messageStyle.alignment = TextAnchor.MiddleCenter;
        messageStyle.normal.textColor = new Color(0.4f, 0.4f, 0.4f);

        EditorGUILayout.LabelField("Select a binding to edit", messageStyle);

        EditorGUILayout.Space(10);

        GUIStyle hintStyle = new GUIStyle(EditorStyles.centeredGreyMiniLabel);
        hintStyle.fontSize = 11;
        EditorGUILayout.LabelField("Click on any binding in the list to view and edit its details", hintStyle);

        EditorGUILayout.EndVertical();
    }

    void DrawBasicInfoSection()
    {
        EditorGUILayout.BeginVertical("box");

        GUILayout.Label("Basic Information", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Name:", GUILayout.Width(80));
        selectedBinding.DisplayName = EditorGUILayout.TextField(selectedBinding.DisplayName);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Store previous object to detect changes
        GameObject previousObject = selectedBinding.TargetObject;

        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Object:", GUILayout.Width(80));
        selectedBinding.TargetObject = (GameObject)EditorGUILayout.ObjectField(
            selectedBinding.TargetObject, typeof(GameObject), true);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Type:", GUILayout.Width(80));
        selectedBinding.ObjectType = (InteractionObjectType)EditorGUILayout.EnumPopup(selectedBinding.ObjectType);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();

        // AUTO-ADD COMPONENT LOGIC
        if (selectedBinding.TargetObject != null && selectedBinding.TargetObject != previousObject)
        {
            AddRequiredHapticComponent(selectedBinding);
        }
    }

    void DrawEventMappingsSection()
    {
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.BeginHorizontal();
        GUILayout.Label($"Event Mappings ({selectedBinding.EventMappings.Count})", EditorStyles.boldLabel);

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("+ Add Event", GUILayout.Width(100), GUILayout.Height(25)))
        {
            AddNewEvent();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        if (selectedBinding.EventMappings.Count == 0)
        {
            DrawNoEventsState();
        }
        else
        {
            for (int i = 0; i < selectedBinding.EventMappings.Count; i++)
            {
                DrawEventMapping(i, selectedBinding.EventMappings[i]);
                EditorGUILayout.Space(10);
            }
        }

        EditorGUILayout.EndVertical();
    }

    void DrawNoEventsState()
    {
        EditorGUILayout.BeginVertical(GUILayout.Height(100));
        EditorGUILayout.Space(20);

        GUIStyle messageStyle = new GUIStyle(EditorStyles.wordWrappedLabel);
        messageStyle.fontSize = 12;
        messageStyle.alignment = TextAnchor.MiddleCenter;
        messageStyle.normal.textColor = new Color(0.5f, 0.5f, 0.5f);

        EditorGUILayout.LabelField("No events configured for this binding", messageStyle);
        EditorGUILayout.LabelField("Add events to define haptic responses", EditorStyles.centeredGreyMiniLabel);

        EditorGUILayout.EndVertical();
    }

    void DrawEventMapping(int index, EventHapticMapping mapping)
    {
        bool isPlaying = Application.isPlaying && currentlyPlayingPatterns.Contains(mapping.PatternName);

        EditorGUILayout.BeginVertical("box");

        // Add playing indicator
        if (isPlaying)
        {
            GUI.backgroundColor = new Color(0.2f, 0.8f, 0.2f, 0.3f);
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("▶ Playing...", EditorStyles.miniBoldLabel);
            EditorGUILayout.EndVertical();
            GUI.backgroundColor = Color.white;
        }

        // Header
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label($"Event #{index + 1}", EditorStyles.miniBoldLabel);

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("✕", GUILayout.Width(20), GUILayout.Height(20)))
        {
            if (EditorUtility.DisplayDialog("Remove Event",
                "Remove this event mapping?", "Yes", "No"))
            {
                selectedBinding.EventMappings.RemoveAt(index);
                return;
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Event selection
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Event Type:", GUILayout.Width(80));

        InteractionEventType[] availableEvents = selectedBinding.ObjectType == InteractionObjectType.WorldObject
            ? worldObjectEvents : uiEvents;

        string[] eventNames = availableEvents.Select(e => FormatEventName(e)).ToArray();
        int currentIndex = System.Array.IndexOf(availableEvents, mapping.EventType);
        if (currentIndex < 0) currentIndex = 0;

        int newIndex = EditorGUILayout.Popup(currentIndex, eventNames, GUILayout.ExpandWidth(true));
        if (newIndex != currentIndex)
        {
            mapping.EventType = availableEvents[newIndex];
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(15);

        // Pattern selection section
        DrawPatternSelection(mapping);

        EditorGUILayout.Space(15);

        // Intensity and Duration
        EditorGUILayout.BeginHorizontal();

        // Intensity
        EditorGUILayout.BeginVertical(GUILayout.Width(250));
        EditorGUILayout.LabelField($"Intensity: {(mapping.intensity * 100):F0}%", EditorStyles.miniLabel);
        mapping.intensity = EditorGUILayout.Slider(mapping.intensity, 0f, 1f);
        EditorGUILayout.EndVertical();

        GUILayout.Space(20);

        // Duration
        EditorGUILayout.BeginVertical(GUILayout.Width(250));
        EditorGUILayout.LabelField($"Duration: {mapping.Duration:F2}s", EditorStyles.miniLabel);
        mapping.Duration = EditorGUILayout.Slider(mapping.Duration, 0.05f, 3f);
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    void DrawPatternSelection(EventHapticMapping mapping)
    {
        EditorGUILayout.BeginVertical();

        // Pattern mode selection
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Pattern Type:", GUILayout.Width(80));

        GUIStyle modeStyle = new GUIStyle(EditorStyles.miniButton);
        modeStyle.fontSize = 11;
        modeStyle.padding = new RectOffset(15, 15, 5, 5);

        GUI.color = patternMode == PatternCreationMode.Static ? staticPatternColor : Color.white;
        if (GUILayout.Button("Static Pattern", patternMode == PatternCreationMode.Static ? modeStyle : EditorStyles.miniButtonLeft,
            GUILayout.Height(25)))
        {
            patternMode = PatternCreationMode.Static;
        }

        GUI.color = patternMode == PatternCreationMode.Dynamic ? dynamicPatternColor : Color.white;
        if (GUILayout.Button("Dynamic Pattern", patternMode == PatternCreationMode.Dynamic ? modeStyle : EditorStyles.miniButtonRight,
            GUILayout.Height(25)))
        {
            patternMode = PatternCreationMode.Dynamic;
            if (string.IsNullOrEmpty(mapping.PatternName) || !mapping.PatternName.StartsWith("dynamic_"))
            {
                // Create a new dynamic pattern ID
                mapping.PatternName = "dynamic_" + System.Guid.NewGuid().ToString().Substring(0, 8);
            }
        }

        GUI.color = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(15);

        // Pattern content based on mode
        if (patternMode == PatternCreationMode.Static)
        {
            DrawStaticPatternSelection(mapping);
        }
        else
        {
            DrawDynamicPatternSelection(mapping);
        }

        EditorGUILayout.EndVertical();
    }

    void DrawStaticPatternSelection(EventHapticMapping mapping)
    {
        patternBrowserScroll = EditorGUILayout.BeginScrollView(patternBrowserScroll, false, false, GUILayout.Height(200));

        foreach (var category in staticPatternDatabase)
        {
            EditorGUILayout.LabelField(category.Key, EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(10);
            EditorGUILayout.BeginVertical();

            foreach (var pattern in category.Value)
            {
                bool isSelected = mapping.PatternName == pattern.Id;

                GUIStyle patternStyle = new GUIStyle(EditorStyles.miniButton);
                patternStyle.alignment = TextAnchor.MiddleLeft;
                patternStyle.padding = new RectOffset(10, 10, 5, 5);

                if (isSelected)
                {
                    patternStyle.normal.background = MakeTex(1, 1, new Color(0.9f, 0.6f, 0.2f, 0.3f));
                }

                if (GUILayout.Button($"{pattern.Name} (I: {pattern.DefaultIntensity * 100:F0}%, D: {pattern.DefaultDuration:F1}s)",
                    patternStyle, GUILayout.ExpandWidth(true)))
                {
                    mapping.PatternName = pattern.Id;
                    mapping.intensity = pattern.DefaultIntensity;
                    mapping.Duration = pattern.DefaultDuration;
                }

                EditorGUILayout.Space(3);
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);
        }

        EditorGUILayout.EndScrollView();
    }

    void DrawDynamicPatternSelection(EventHapticMapping mapping)
    {
        EditorGUILayout.BeginVertical("box");

        // Create new pattern button
        if (!showPatternCreator)
        {
            EditorGUILayout.HelpBox("Dynamic patterns allow you to create custom vibration patterns by selecting specific actuators.",
                MessageType.Info);

            EditorGUILayout.Space(10);

            if (GUILayout.Button("Create New Dynamic Pattern", GUILayout.Height(30)))
            {
                showPatternCreator = true;
                newPattern = new CustomPatternEditorData();
                newPattern.PatternId = mapping.PatternName;
            }
        }
        else
        {
            DrawPatternCreator(mapping);
        }

        // Show existing dynamic patterns if any
        List<CustomPatternEditorData> patterns = LoadDynamicPatterns();
        if (patterns.Count > 0)
        {
            EditorGUILayout.Space(15);
            EditorGUILayout.LabelField("Existing Dynamic Patterns:", EditorStyles.miniBoldLabel);

            foreach (var pattern in patterns)
            {
                bool isSelected = mapping.PatternName == pattern.PatternId;

                EditorGUILayout.BeginHorizontal();

                if (GUILayout.Button(isSelected ? "✓" : "○", GUILayout.Width(25)))
                {
                    mapping.PatternName = pattern.PatternId;
                }

                EditorGUILayout.LabelField($"{pattern.Name} ({pattern.Elements.Count} actuators)",
                    GUILayout.ExpandWidth(true));

                if (GUILayout.Button("Edit", GUILayout.Width(60)))
                {
                    newPattern = pattern;
                    showPatternCreator = true;
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.EndVertical();
    }

    void DrawPatternCreator(EventHapticMapping mapping)
    {
        customPatternScroll = EditorGUILayout.BeginScrollView(customPatternScroll, false, false, GUILayout.Height(250));

        EditorGUILayout.BeginVertical("box");

        // Pattern name
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Pattern Name:", GUILayout.Width(100));
        newPattern.Name = EditorGUILayout.TextField(newPattern.Name);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Global settings
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Repeat Frequency:", GUILayout.Width(120));
        newPattern.RepeatFrequency = EditorGUILayout.Slider(newPattern.RepeatFrequency, 0.1f, 10f);
        GUILayout.Label($"{newPattern.RepeatFrequency:F1} Hz", GUILayout.Width(60));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Actuator selection
        EditorGUILayout.LabelField("Select Actuators to Vibrate:", EditorStyles.miniBoldLabel);

        DrawActuatorSelection("Left Hand", new string[] { "left_thumb", "left_index", "left_middle", "left_ring", "left_pinky", "left_palm" });
        DrawActuatorSelection("Right Hand", new string[] { "right_thumb", "right_index", "right_middle", "right_ring", "right_pinky", "right_palm" });
        DrawActuatorSelection("Front Suit", new string[] { "suit_front_left_up", "suit_front_left_down", "suit_front_right_up", "suit_front_right_down" });
        DrawActuatorSelection("Back Suit", new string[] { "suit_back_left_up", "suit_back_left_down", "suit_back_right_up", "suit_back_right_down" });

        EditorGUILayout.Space(10);

        // Selected actuators details
        if (newPattern.Elements.Count > 0)
        {
            EditorGUILayout.LabelField("Selected Actuators:", EditorStyles.miniBoldLabel);

            for (int i = 0; i < newPattern.Elements.Count; i++)
            {
                var element = newPattern.Elements[i];

                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.LabelField(element.ActuatorName, GUILayout.Width(120));

                GUILayout.Label("Intensity:", GUILayout.Width(60));
                element.Intensity = EditorGUILayout.Slider(element.Intensity, 0f, 1f, GUILayout.Width(100));

                GUILayout.Label("Duration:", GUILayout.Width(50));
                element.Duration = EditorGUILayout.Slider(element.Duration, 0.05f, 2f, GUILayout.Width(100));

                if (GUILayout.Button("✕", GUILayout.Width(25)))
                {
                    newPattern.Elements.RemoveAt(i);
                    i--;
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.EndVertical();

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);

        // Save/Cancel buttons
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Save Pattern", GUILayout.Height(30)))
        {
            SaveDynamicPattern(mapping);
            showPatternCreator = false;
        }

        if (GUILayout.Button("Cancel", GUILayout.Height(30)))
        {
            showPatternCreator = false;
        }

        EditorGUILayout.EndHorizontal();
    }

    void DrawActuatorSelection(string groupName, string[] actuatorIds)
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(groupName, EditorStyles.miniBoldLabel);

        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(10);
        EditorGUILayout.BeginVertical();

        foreach (var actuatorId in actuatorIds)
        {
            bool isSelected = newPattern.Elements.Any(e => e.ActuatorName == actuatorId);

            EditorGUILayout.BeginHorizontal();

            bool newSelection = EditorGUILayout.Toggle(isSelected, GUILayout.Width(20));

            if (newSelection != isSelected)
            {
                if (newSelection)
                {
                    var element = new PatternElement
                    {
                        ActuatorName = actuatorId,
                        Intensity = 0.5f,
                        Duration = 0.2f
                    };
                    newPattern.Elements.Add(element);
                }
                else
                {
                    newPattern.Elements.RemoveAll(e => e.ActuatorName == actuatorId);
                }
            }

            EditorGUILayout.LabelField(FormatActuatorName(actuatorId), EditorStyles.miniLabel);

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    void SaveDynamicPattern(EventHapticMapping mapping)
    {
        if (string.IsNullOrEmpty(newPattern.Name))
        {
            EditorUtility.DisplayDialog("Error", "Please enter a pattern name.", "OK");
            return;
        }

        if (newPattern.Elements.Count == 0)
        {
            EditorUtility.DisplayDialog("Error", "Please select at least one actuator.", "OK");
            return;
        }

        // Update pattern ID in mapping
        mapping.PatternName = newPattern.PatternId;

        // Save to EditorPrefs
        List<CustomPatternEditorData> patterns = LoadDynamicPatterns();

        // Check if pattern already exists
        var existingPattern = patterns.FirstOrDefault(p => p.PatternId == newPattern.PatternId);
        if (existingPattern != null)
        {
            // Update existing
            existingPattern.Name = newPattern.Name;
            existingPattern.Elements = newPattern.Elements;
            existingPattern.RepeatFrequency = newPattern.RepeatFrequency;
        }
        else
        {
            // Add new
            patterns.Add(new CustomPatternEditorData
            {
                PatternId = newPattern.PatternId,
                Name = newPattern.Name,
                Elements = new List<PatternElement>(newPattern.Elements),
                RepeatFrequency = newPattern.RepeatFrequency
            });
        }

        // Save to EditorPrefs
        string json = JsonUtility.ToJson(new PatternListWrapper { Patterns = patterns });
        EditorPrefs.SetString("BHaptics_DynamicPatterns", json);

        EditorUtility.SetDirty(database);
        Debug.Log($"Saved dynamic pattern: {newPattern.Name} with {newPattern.Elements.Count} actuators");
    }

    List<CustomPatternEditorData> LoadDynamicPatterns()
    {
        string json = EditorPrefs.GetString("BHaptics_DynamicPatterns", "");
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                var wrapper = JsonUtility.FromJson<PatternListWrapper>(json);
                return wrapper.Patterns ?? new List<CustomPatternEditorData>();
            }
            catch
            {
                return new List<CustomPatternEditorData>();
            }
        }
        return new List<CustomPatternEditorData>();
    }

    string FormatEventName(InteractionEventType eventType)
    {
        return System.Text.RegularExpressions.Regex.Replace(
            eventType.ToString(),
            "([a-z])([A-Z])",
            "$1 $2");
    }

    string FormatActuatorName(string actuatorId)
    {
        return System.Text.RegularExpressions.Regex.Replace(
            actuatorId.Replace("_", " "),
            @"\b\w",
            m => m.Value.ToUpper());
    }

    List<InteractionHapticBinding> GetFilteredBindings()
    {
        if (database == null) return new List<InteractionHapticBinding>();

        IEnumerable<InteractionHapticBinding> filtered = database.Bindings;

        if (!showAllTypes)
        {
            filtered = filtered.Where(b => b.ObjectType == filterType);
        }

        if (!string.IsNullOrEmpty(searchString))
        {
            string searchLower = searchString.ToLower();
            filtered = filtered.Where(b =>
                (b.DisplayName != null && b.DisplayName.ToLower().Contains(searchLower)) ||
                (b.TargetObject != null && b.TargetObject.name.ToLower().Contains(searchLower)));
        }

        return filtered.ToList();
    }

    void CreateDatabase()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "Create Haptic Database",
            "HapticInteractionDatabase",
            "asset",
            "Create a new haptic interaction database");

        if (!string.IsNullOrEmpty(path))
        {
            database = ScriptableObject.CreateInstance<HapticInteractionDatabase>();
            AssetDatabase.CreateAsset(database, path);
            AssetDatabase.SaveAssets();
            selectedBinding = null;
            selectedBindingIndex = -1;

            Debug.Log($"Created database at: {path}");
        }
    }

    void SaveDatabase()
    {
        if (database != null)
        {
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            Debug.Log("Database saved!");
        }
    }

    void FindDatabaseInProject()
    {
        string[] guids = AssetDatabase.FindAssets("t:HapticInteractionDatabase");
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            database = AssetDatabase.LoadAssetAtPath<HapticInteractionDatabase>(path);
            Debug.Log($"Found database: {path}");
        }
        else
        {
            Debug.Log("No database found in project.");
        }
    }

    void ScanSceneForHapticObjects()
    {
        if (database == null)
        {
            Debug.LogError("No database selected!");
            return;
        }

        int addedCount = 0;

        // Find all objects with HapticInteractionObject (3D)
        var hapticObjects = FindObjectsOfType<HapticInteractionObject>(true);
        foreach (var hapticObj in hapticObjects)
        {
            // Check if already in database
            bool exists = database.Bindings.Any(b => b.TargetObject == hapticObj.gameObject);

            if (!exists)
            {
                var binding = new InteractionHapticBinding();
                binding.TargetObject = hapticObj.gameObject;
                binding.DisplayName = hapticObj.displayName;
                binding.ObjectType = InteractionObjectType.WorldObject;

                // Add default 3D event
                var defaultEvent = new EventHapticMapping(
                    InteractionEventType.OnTriggerEnter,
                    "left_palm",
                    0.6f,
                    0.3f
                );
                binding.EventMappings.Add(defaultEvent);

                database.Bindings.Add(binding);
                addedCount++;

                Debug.Log($"➕ Added 3D object: {hapticObj.gameObject.name} to database");
            }
        }

        // Find all UI haptic objects
        var uiHaptics = FindObjectsOfType<HapticUIHaptics>(true);
        foreach (var uiHaptic in uiHaptics)
        {
            bool exists = database.Bindings.Any(b => b.TargetObject == uiHaptic.gameObject);

            if (!exists)
            {
                var binding = new InteractionHapticBinding();
                binding.TargetObject = uiHaptic.gameObject;
                binding.DisplayName = uiHaptic.displayName;
                binding.ObjectType = InteractionObjectType.UI;

                // Add default UI event
                var defaultEvent = new EventHapticMapping(
                    InteractionEventType.UIButtonClick,
                    "click",
                    0.5f,
                    0.1f
                );
                binding.EventMappings.Add(defaultEvent);

                database.Bindings.Add(binding);
                addedCount++;

                Debug.Log($"➕ Added UI object: {uiHaptic.gameObject.name} to database");
            }
        }

        if (addedCount > 0)
        {
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            Debug.Log($"✅ Added {addedCount} new objects to database!");
        }
        else
        {
            Debug.Log("ℹ️ No new haptic objects found in scene");
        }
    }

    void AddRequiredHapticComponent(InteractionHapticBinding binding)
    {
        if (binding.TargetObject == null) return;

        // AUTO-DETECT if it's a UI object (safety check)
        bool isUIObject = IsUIObject(binding.TargetObject);

        // If binding type doesn't match actual object type, fix it
        if (isUIObject && binding.ObjectType != InteractionObjectType.UI)
        {
            binding.ObjectType = InteractionObjectType.UI;
            Debug.Log($"🔄 Auto-corrected {binding.TargetObject.name} to UI type");
        }
        else if (!isUIObject && binding.ObjectType != InteractionObjectType.WorldObject)
        {
            binding.ObjectType = InteractionObjectType.WorldObject;
            Debug.Log($"🔄 Auto-corrected {binding.TargetObject.name} to 3D type");
        }

        if (binding.ObjectType == InteractionObjectType.WorldObject)
        {
            // FIRST: Check and remove UI component if it exists
            var uiComponent = binding.TargetObject.GetComponent<HapticUIHaptics>();
            if (uiComponent != null)
            {
                Undo.DestroyObjectImmediate(uiComponent);
                Debug.Log($"🔄 Removed HapticUIHaptics from {binding.TargetObject.name}");
            }

            // Add HapticInteractionObject if missing
            var component = binding.TargetObject.GetComponent<HapticInteractionObject>();
            if (component == null)
            {
                component = Undo.AddComponent<HapticInteractionObject>(binding.TargetObject);
                component.displayName = string.IsNullOrEmpty(binding.DisplayName) ?
                    binding.TargetObject.name : binding.DisplayName;

                // Auto-setup for 3D objects
                component.addColliderIfMissing = true;
                component.makeTrigger = true;
                component.useCollisionEvents = true;
                component.useTriggerEvents = true;
                component.showDebug = true;

                // Set up tags for detection
                component.triggerTags = new string[] { "Hands", "Suite", "Finger" };
                component.checkParentTags = true;

                EditorUtility.SetDirty(binding.TargetObject);
                Debug.Log($"✅ Auto-added HapticInteractionObject to {binding.TargetObject.name}");
            }
            else
            {
                Debug.Log($"ℹ️ {binding.TargetObject.name} already has HapticInteractionObject");
            }
        }
        else if (binding.ObjectType == InteractionObjectType.UI)
        {
            // FIRST: Check and remove 3D component if it exists
            var worldComponent = binding.TargetObject.GetComponent<HapticInteractionObject>();
            if (worldComponent != null)
            {
                Undo.DestroyObjectImmediate(worldComponent);
                Debug.Log($"🔄 Removed HapticInteractionObject from {binding.TargetObject.name}");
            }

            // Check if it has Selectable component (required for HapticUIHaptics)
            var selectable = binding.TargetObject.GetComponent<Selectable>();
            if (selectable == null)
            {
                // Try to add a Button component if none exists
                if (binding.TargetObject.GetComponent<Button>() == null &&
                    binding.TargetObject.GetComponent<Toggle>() == null &&
                    binding.TargetObject.GetComponent<Slider>() == null)
                {
                    var button = Undo.AddComponent<Button>(binding.TargetObject);
                    button.transition = Selectable.Transition.None;
                    Debug.Log($"➕ Added Button component to {binding.TargetObject.name} for UI haptics");
                }
            }

            // Add HapticUIHaptics if missing
            var component = binding.TargetObject.GetComponent<HapticUIHaptics>();
            if (component == null)
            {
                component = Undo.AddComponent<HapticUIHaptics>(binding.TargetObject);
                component.displayName = string.IsNullOrEmpty(binding.DisplayName) ?
                    binding.TargetObject.name : binding.DisplayName;

                // Auto-setup for UI objects
                component.useClickEvents = true;
                component.usePointerEvents = true;
                component.useSelectEvents = true;

                EditorUtility.SetDirty(binding.TargetObject);
                Debug.Log($"✅ Auto-added HapticUIHaptics to {binding.TargetObject.name}");
            }
            else
            {
                Debug.Log($"ℹ️ {binding.TargetObject.name} already has HapticUIHaptics");
            }
        }
    }
    void AddNewBinding()
    {
        if (database == null) return;

        var newBinding = new InteractionHapticBinding();
        newBinding.DisplayName = "New Binding " + (database.Bindings.Count + 1);

        // Default to WorldObject, but will be auto-corrected when object is assigned
        newBinding.ObjectType = InteractionObjectType.WorldObject;

        newBinding.EventMappings.Add(new EventHapticMapping(
            InteractionEventType.Grab,
            "grab",
            0.7f,
            0.3f));

        database.Bindings.Add(newBinding);
        selectedBinding = newBinding;
        selectedBindingIndex = database.Bindings.Count - 1;

        EditorUtility.SetDirty(database);
    }
    void AddNewEvent()
    {
        if (selectedBinding == null) return;

        var newEvent = new EventHapticMapping();

        if (selectedBinding.ObjectType == InteractionObjectType.WorldObject)
        {
            newEvent.EventType = InteractionEventType.Grab;
            newEvent.PatternName = "grab";
        }
        else
        {
            newEvent.EventType = InteractionEventType.UIButtonClick;
            newEvent.PatternName = "click";
        }

        newEvent.intensity = 0.5f;
        newEvent.Duration = 0.2f;

        selectedBinding.EventMappings.Add(newEvent);
        EditorUtility.SetDirty(database);
    }

    void DuplicateBinding(InteractionHapticBinding binding)
    {
        var duplicate = new InteractionHapticBinding();
        duplicate.DisplayName = binding.DisplayName + " (Copy)";
        duplicate.TargetObject = binding.TargetObject;
        duplicate.ObjectType = binding.ObjectType;

        foreach (var mapping in binding.EventMappings)
        {
            duplicate.EventMappings.Add(new EventHapticMapping(
                mapping.EventType,
                mapping.PatternName,
                mapping.intensity,
                mapping.Duration));
        }

        database.Bindings.Add(duplicate);
        selectedBinding = duplicate;
        selectedBindingIndex = database.Bindings.Count - 1;

        EditorUtility.SetDirty(database);
    }

    void DeleteBinding(InteractionHapticBinding binding, int index)
    {
        if (EditorUtility.DisplayDialog("Delete Binding",
            $"Delete '{binding.DisplayName}'?", "Yes", "No"))
        {
            database.Bindings.RemoveAt(index);
            if (selectedBinding == binding)
            {
                selectedBinding = null;
                selectedBindingIndex = -1;
            }
            EditorUtility.SetDirty(database);
        }
    }

    // FIXED: Smart Update Binding - Updates without clearing events
    void UpdateBinding(InteractionHapticBinding binding)
    {
        if (binding.TargetObject == null)
        {
            Debug.LogWarning("Cannot update binding: No target object assigned");
            EditorUtility.DisplayDialog("Update Failed", "Please assign a target object first.", "OK");
            return;
        }

        // Store the original event mappings
        var originalEvents = new List<EventHapticMapping>(binding.EventMappings);

        // Check what component exists and update accordingly
        bool isUI = IsUIObject(binding.TargetObject);

        if (isUI)
        {
            // It's a UI object
            var uiComponent = binding.TargetObject.GetComponent<HapticUIHaptics>();
            if (uiComponent != null)
            {
                // Update binding from component
                string oldName = binding.DisplayName;
                binding.DisplayName = uiComponent.displayName;
                binding.ObjectType = InteractionObjectType.UI;

                Debug.Log($"Updated UI binding: {oldName} -> {binding.DisplayName}");
            }
            else
            {
                // Component is missing, ask to add it
                if (EditorUtility.DisplayDialog("Missing Component",
                    $"{binding.TargetObject.name} doesn't have a HapticUIHaptics component. Add it now?",
                    "Add", "Cancel"))
                {
                    AddRequiredHapticComponent(binding);
                }
            }
        }
        else
        {
            // It's a 3D object
            var worldComponent = binding.TargetObject.GetComponent<HapticInteractionObject>();
            if (worldComponent != null)
            {
                // Update binding from component
                string oldName = binding.DisplayName;
                binding.DisplayName = worldComponent.displayName;
                binding.ObjectType = InteractionObjectType.WorldObject;

                Debug.Log($"Updated 3D binding: {oldName} -> {binding.DisplayName}");
            }
            else
            {
                // Component is missing, ask to add it
                if (EditorUtility.DisplayDialog("Missing Component",
                    $"{binding.TargetObject.name} doesn't have a HapticInteractionObject component. Add it now?",
                    "Add", "Cancel"))
                {
                    AddRequiredHapticComponent(binding);
                }
            }
        }

        // Restore the original events (don't clear them)
        // The events are already there, we just don't want to clear them
        // The above code only updates display name and object type

        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();

        Debug.Log($"✅ Successfully updated binding: {binding.DisplayName}");
        Debug.Log($"   - Type: {(binding.ObjectType == InteractionObjectType.UI ? "UI" : "3D")}");
        Debug.Log($"   - Events preserved: {binding.EventMappings.Count}");
    }

    void TestBindingEvents(InteractionHapticBinding binding)
    {
        if (!Application.isPlaying)
        {
            EditorUtility.DisplayDialog("Test Failed", "You must be in Play Mode to test haptic events.", "OK");
            return;
        }

        Debug.Log($"Testing events for: {binding.DisplayName}");

        // Stop any existing haptics
        BhapticsLibrary.StopAll();

        // Play each event mapping
        foreach (var mapping in binding.EventMappings)
        {
            PlayHapticPattern(mapping);
            Debug.Log($"  Event: {FormatEventName(mapping.EventType)} → Pattern: {mapping.PatternName}");
            Debug.Log($"    Intensity: {(mapping.intensity * 100):F0}%, Duration: {mapping.Duration:F2}s");
        }
    }

    // Add this field to track currently playing patterns
    private List<string> currentlyPlayingPatterns = new List<string>();

    // Modify the PlayHapticPattern method to track patterns
    void PlayHapticPattern(EventHapticMapping mapping)
    {
        if (string.IsNullOrEmpty(mapping.PatternName))
            return;

        // Track this pattern
        if (!currentlyPlayingPatterns.Contains(mapping.PatternName))
            currentlyPlayingPatterns.Add(mapping.PatternName);

        // Check if it's a dynamic pattern
        if (mapping.PatternName.StartsWith("dynamic_"))
        {
            PlayDynamicPattern(mapping.PatternName, mapping.intensity, mapping.Duration);
        }
        else
        {
            // Play static pattern
            BhapticsLibrary.PlayParam(mapping.PatternName, mapping.intensity, mapping.Duration, 0f, 0f);
        }
    }

    // Add a method to stop all patterns
    void StopAllHapticPatterns()
    {
        currentlyPlayingPatterns.Clear();
        if (Application.isPlaying)
        {
            BhapticsLibrary.StopAll();
        }
    }

    void PlayDynamicPattern(string patternId, float intensity, float duration)
    {
        // Load dynamic patterns from EditorPrefs
        List<CustomPatternEditorData> patterns = LoadDynamicPatterns();
        var pattern = patterns.FirstOrDefault(p => p.PatternId == patternId);

        if (pattern == null)
        {
            Debug.LogWarning($"Dynamic pattern not found: {patternId}");
            return;
        }

        // Play each element in the dynamic pattern
        foreach (var element in pattern.Elements)
        {
            // Apply global intensity and duration scaling
            float scaledIntensity = element.Intensity * intensity;
            float scaledDuration = Mathf.Min(element.Duration, duration);

            BhapticsLibrary.PlayParam(element.ActuatorName, scaledIntensity, scaledDuration, 0f, 0f);
        }
    }

    void ExportToJson()
    {
        if (database == null) return;

        string json = JsonUtility.ToJson(database, true);
        string path = EditorUtility.SaveFilePanel("Export Database", "", "haptic_database.json", "json");

        if (!string.IsNullOrEmpty(path))
        {
            System.IO.File.WriteAllText(path, json);
            Debug.Log($"Database exported to: {path}");
        }
    }

    private Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
            pix[i] = col;
        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }

    // SCENE MANAGER METHODS - UPDATED TO SEPARATE UI AND 3D
    void DrawSceneManager()
    {
        sceneManagerScroll = EditorGUILayout.BeginScrollView(sceneManagerScroll, GUILayout.ExpandHeight(true));

        EditorGUILayout.BeginVertical("box");

        // Header
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("🌐 Scene Haptic Objects", EditorStyles.boldLabel, GUILayout.ExpandWidth(true));

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("🔄 Refresh", GUILayout.Width(100)))
        {
            RefreshSceneObjects();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Stats
        int totalObjects = sceneObjects.Count;
        int enabledObjects = sceneObjects.Count(o => o.isEnabled);
        int inDatabaseObjects = sceneObjects.Count(o => o.inDatabase);
        int uiObjects = sceneObjects.Count(o => o.isUI);
        int worldObjects = sceneObjects.Count(o => !o.isUI);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"Total: {totalObjects}", EditorStyles.miniLabel, GUILayout.Width(80));
        EditorGUILayout.LabelField($"Enabled: {enabledObjects}", EditorStyles.miniLabel, GUILayout.Width(80));
        EditorGUILayout.LabelField($"In DB: {inDatabaseObjects}", EditorStyles.miniLabel, GUILayout.Width(80));
        EditorGUILayout.LabelField($"UI: {uiObjects}", EditorStyles.miniLabel, GUILayout.Width(60));
        EditorGUILayout.LabelField($"3D: {worldObjects}", EditorStyles.miniLabel, GUILayout.Width(60));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // Separate UI and 3D objects with foldouts
        if (sceneObjects.Count == 0)
        {
            EditorGUILayout.HelpBox("No haptic objects found in the scene. Add HapticInteractionObject or HapticUIHaptics components to objects.", MessageType.Info);
        }
        else
        {
            // UI Objects Section
            DrawUIObjectsSection(uiObjects);

            EditorGUILayout.Space(15);

            // 3D Objects Section
            Draw3DObjectsSection(worldObjects);
        }

        EditorGUILayout.EndVertical();

        EditorGUILayout.EndScrollView();
    }

    void DrawUIObjectsSection(int uiObjectsCount)
    {
        // UI Objects Foldout
        showUIObjectsInScene = EditorGUILayout.Foldout(showUIObjectsInScene,
            $" UI Objects ({uiObjectsCount})", true,
            new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold });

        if (showUIObjectsInScene)
        {
            var uiObjects = sceneObjects.Where(o => o.isUI).ToList();

            if (uiObjects.Count == 0)
            {
                EditorGUILayout.HelpBox("No UI haptic objects found in the scene.", MessageType.Info);
            }
            else
            {
                EditorGUILayout.BeginVertical("box", GUILayout.ExpandWidth(true));

                foreach (var sceneObj in uiObjects)
                {
                    DrawSceneObjectCard(sceneObj);
                    EditorGUILayout.Space(5);
                }

                EditorGUILayout.EndVertical();
            }
        }
    }

    void Draw3DObjectsSection(int worldObjectsCount)
    {
        // 3D Objects Foldout
        show3DObjectsInScene = EditorGUILayout.Foldout(show3DObjectsInScene,
            $" 3D Objects ({worldObjectsCount})", true,
            new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold });

        if (show3DObjectsInScene)
        {
            var worldObjects = sceneObjects.Where(o => !o.isUI).ToList();

            if (worldObjects.Count == 0)
            {
                EditorGUILayout.HelpBox("No 3D haptic objects found in the scene.", MessageType.Info);
            }
            else
            {
                EditorGUILayout.BeginVertical("box", GUILayout.ExpandWidth(true));

                foreach (var sceneObj in worldObjects)
                {
                    DrawSceneObjectCard(sceneObj);
                    EditorGUILayout.Space(5);
                }

                EditorGUILayout.EndVertical();
            }
        }
    }

    void DrawSceneObjectCard(SceneHapticObject sceneObj)
    {
        EditorGUILayout.BeginVertical("box");

        // Object info
        EditorGUILayout.BeginHorizontal();

        // Object icon and name
        GUIContent objectContent = new GUIContent(
            sceneObj.gameObject.name,
            EditorGUIUtility.ObjectContent(sceneObj.gameObject, typeof(GameObject)).image
        );

        if (GUILayout.Button(objectContent, EditorStyles.label, GUILayout.Height(20)))
        {
            Selection.activeGameObject = sceneObj.gameObject;
            EditorGUIUtility.PingObject(sceneObj.gameObject);
        }

        GUILayout.FlexibleSpace();

        // Type indicator with icon
        GUIStyle typeStyle = new GUIStyle(EditorStyles.miniLabel);
        typeStyle.padding = new RectOffset(4, 4, 2, 2);

        if (sceneObj.isUI)
        {
            GUI.color = uiTypeColor;
            GUILayout.Label(" UI", typeStyle);
        }
        else
        {
            GUI.color = worldTypeColor;
            GUILayout.Label(" 3D", typeStyle);
        }
        GUI.color = Color.white;

        EditorGUILayout.EndHorizontal();

        // Status and actions
        EditorGUILayout.BeginHorizontal();

        // Status indicators
        GUIStyle statusStyle = new GUIStyle(EditorStyles.miniLabel);
        statusStyle.padding = new RectOffset(4, 4, 2, 2);

        // Enabled status
        if (sceneObj.isEnabled)
        {
            GUI.color = Color.green;
            GUILayout.Label("✓", statusStyle, GUILayout.Width(15));
        }
        else
        {
            GUI.color = Color.red;
            GUILayout.Label("✗", statusStyle, GUILayout.Width(15));
        }
        GUI.color = Color.white;

        // Database status
        if (sceneObj.inDatabase)
        {
            GUI.color = new Color(0.2f, 0.5f, 0.8f);
            GUILayout.Label("💾", statusStyle, GUILayout.Width(20));
        }
        else
        {
            GUI.color = Color.gray;
            GUILayout.Label("📄", statusStyle, GUILayout.Width(20));
        }
        GUI.color = Color.white;

        GUILayout.FlexibleSpace();

        // Action buttons
        if (sceneObj.inDatabase)
        {
            if (GUILayout.Button("🗑️ Clean", GUILayout.Width(70)))
            {
                RemoveComponentAndBinding(sceneObj);
            }
        }
        else
        {
            if (GUILayout.Button("Add to DB", GUILayout.Width(70)))
            {
                AddToDatabase(sceneObj);
            }
        }

        // Enable/Disable button
        if (sceneObj.isEnabled)
        {
            if (GUILayout.Button("Disable", GUILayout.Width(70)))
            {
                ToggleComponent(sceneObj, false);
            }
        }
        else
        {
            if (GUILayout.Button("Enable", GUILayout.Width(70)))
            {
                ToggleComponent(sceneObj, true);
            }
        }

        // Ping button
        if (GUILayout.Button("📍", GUILayout.Width(30)))
        {
            Selection.activeGameObject = sceneObj.gameObject;
            EditorGUIUtility.PingObject(sceneObj.gameObject);
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    void RefreshSceneObjects()
    {
        sceneObjects.Clear();

        // Find all HapticInteractionObject components
        var hapticObjects = FindObjectsOfType<HapticInteractionObject>(true);
        foreach (var hapticObj in hapticObjects)
        {
            var sceneObj = new SceneHapticObject
            {
                gameObject = hapticObj.gameObject,
                component = hapticObj,
                isUI = false,
                isEnabled = hapticObj.enabled
            };

            // Check if in database
            sceneObj.binding = database.Bindings.FirstOrDefault(b => b.TargetObject == hapticObj.gameObject);
            sceneObj.inDatabase = sceneObj.binding != null;

            sceneObjects.Add(sceneObj);
        }

        // Find all HapticUIHaptics components
        var uiHaptics = FindObjectsOfType<HapticUIHaptics>(true);
        foreach (var uiHaptic in uiHaptics)
        {
            var sceneObj = new SceneHapticObject
            {
                gameObject = uiHaptic.gameObject,
                component = uiHaptic,
                isUI = true,
                isEnabled = uiHaptic.enabled
            };

            // Check if in database
            sceneObj.binding = database.Bindings.FirstOrDefault(b => b.TargetObject == uiHaptic.gameObject);
            sceneObj.inDatabase = sceneObj.binding != null;

            sceneObjects.Add(sceneObj);
        }

        Debug.Log($"Refreshed scene objects: Found {sceneObjects.Count} haptic objects ({sceneObjects.Count(o => o.isUI)} UI, {sceneObjects.Count(o => !o.isUI)} 3D)");
    }

    void AddToDatabase(SceneHapticObject sceneObj)
    {
        var binding = new InteractionHapticBinding();
        binding.TargetObject = sceneObj.gameObject;

        // Set display name
        if (sceneObj.isUI)
        {
            var uiHaptic = sceneObj.component as HapticUIHaptics;
            binding.DisplayName = string.IsNullOrEmpty(uiHaptic.displayName) ?
                sceneObj.gameObject.name : uiHaptic.displayName;
            binding.ObjectType = InteractionObjectType.UI;

            // Add default UI event
            var defaultEvent = new EventHapticMapping(
                InteractionEventType.UIButtonClick,
                "click",
                0.5f,
                0.1f
            );
            binding.EventMappings.Add(defaultEvent);
        }
        else
        {
            var hapticObj = sceneObj.component as HapticInteractionObject;
            binding.DisplayName = string.IsNullOrEmpty(hapticObj.displayName) ?
                sceneObj.gameObject.name : hapticObj.displayName;
            binding.ObjectType = InteractionObjectType.WorldObject;

            // Add default 3D event
            var defaultEvent = new EventHapticMapping(
                InteractionEventType.OnTriggerEnter,
                "left_palm",
                0.6f,
                0.3f
            );
            binding.EventMappings.Add(defaultEvent);
        }

        database.Bindings.Add(binding);
        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();

        // Update scene object
        sceneObj.inDatabase = true;
        sceneObj.binding = binding;

        Debug.Log($"✅ Added {sceneObj.gameObject.name} to database");
    }

    void RemoveComponentAndBinding(SceneHapticObject sceneObj)
    {
        if (sceneObj == null) return;

        // Ask for confirmation
        if (!EditorUtility.DisplayDialog("Clean Haptic Object",
            $"Remove haptic component from {sceneObj.gameObject.name} and delete from database?",
            "Yes", "No"))
        {
            return;
        }

        // Store references
        GameObject targetObject = sceneObj.gameObject;
        InteractionHapticBinding bindingToRemove = sceneObj.binding;

        // Remove component from GameObject
        if (sceneObj.component != null)
        {
            Undo.DestroyObjectImmediate(sceneObj.component);
            Debug.Log($"🗑️ Removed {sceneObj.component.GetType().Name} from {targetObject.name}");
        }

        // Remove binding from database
        if (bindingToRemove != null && database != null)
        {
            database.Bindings.Remove(bindingToRemove);
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            Debug.Log($"🗑️ Removed binding for {targetObject.name} from database");
        }

        // Refresh the scene objects list
        RefreshSceneObjects();
        Debug.Log($"✅ Cleaned {targetObject.name} (removed component and database entry)");
    }

    void ToggleComponent(SceneHapticObject sceneObj, bool enable)
    {
        if (sceneObj.component != null)
        {
            sceneObj.component.enabled = enable;
            sceneObj.isEnabled = enable;
            EditorUtility.SetDirty(sceneObj.component);
            Debug.Log($"{(enable ? "✅ Enabled" : "❌ Disabled")} {sceneObj.gameObject.name}");
        }
    }
}

// Helper classes for dynamic patterns (stored in EditorPrefs)
[System.Serializable]
public class CustomPatternEditorData
{
    public string PatternId;
    public string Name;
    public List<PatternElement> Elements = new List<PatternElement>();
    public float RepeatFrequency = 1.0f;

    public CustomPatternEditorData()
    {
        PatternId = "dynamic_" + System.Guid.NewGuid().ToString().Substring(0, 8);
        Name = "New Dynamic Pattern";
    }
}

[System.Serializable]
public class PatternElement
{
    public string ActuatorName;
    public float Intensity = 0.5f;
    public float Duration = 0.2f;
}

[System.Serializable]
public class PatternDefinition
{
    public string Name;
    public string Id;
    public float DefaultIntensity;
    public float DefaultDuration;

    public PatternDefinition(string name, string id, float intensity, float duration)
    {
        Name = name;
        Id = id;
        DefaultIntensity = intensity;
        DefaultDuration = duration;
    }
}

[System.Serializable]
class PatternListWrapper
{
    public List<CustomPatternEditorData> Patterns;
}
#endif