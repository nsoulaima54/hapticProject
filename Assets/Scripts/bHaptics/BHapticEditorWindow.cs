//#if UNITY_EDITOR
//using UnityEngine;
//using UnityEditor;
//using Bhaptics.SDK2;
//using System.Collections.Generic;
//using System.Linq;

//public class BHapticEditorWindow : EditorWindow
//{
//    [System.Serializable]
//    class Finger
//    {
//        public string Name;
//        public string Pattern;
//        public bool Active;
//        public float Intensity = 1f;
//        public Color Color = Color.white;
//        public float lastPlayTime;
//    }

//    [System.Serializable]
//    class SuitArea
//    {
//        public string Name;
//        public string Pattern;
//        public bool Active;
//        public float Intensity = 1f;
//        public Color Color = Color.white;
//        public float lastPlayTime;
//    }

//    [System.Serializable]
//    class PredefinedPattern
//    {
//        public string Name;
//        public string Pattern;
//        public bool Active;
//        public float Intensity = 1f;
//        public Color Color = Color.white;
//        public float lastPlayTime;
//        public bool ShowButtons = true;
//        public float pauseTimer = 0f;
//        public bool isPausing = false;
//    }

//    [System.Serializable]
//    class CustomPatternElement
//    {
//        public string Name;
//        public string Pattern;
//        public float Intensity = 1f;
//        public bool IsSuitArea = false;
//        public float Duration = 0.2f;
//    }

//    [System.Serializable]
//    class CustomPattern
//    {
//        public string Name = "New Pattern";
//        public List<CustomPatternElement> Elements = new List<CustomPatternElement>();
//        public bool Active;
//        public float lastPlayTime;
//        public bool isPausing = false;
//        public bool ShowButtons = true;
//        public Color Color = Color.white;
//        public float RepeatInterval = 1.0f;
//        public float PatternDuration = 0.2f;
//    }

//    List<Finger> leftFingers = new List<Finger>();
//    List<Finger> rightFingers = new List<Finger>();
//    List<SuitArea> frontSuitAreas = new List<SuitArea>();
//    List<SuitArea> backSuitAreas = new List<SuitArea>();
//    List<PredefinedPattern> predefinedPatterns = new List<PredefinedPattern>();
//    List<CustomPattern> customPatterns = new List<CustomPattern>();

//    private Texture2D logoTexture;
//    private Texture2D handsIcon;
//    private Texture2D suitIcon;
//    private Texture2D patternsIcon;
//    private Texture2D customIcon;

//    // Color themes
//    private Color leftHandColor = new Color(0.2f, 0.4f, 0.8f);
//    private Color rightHandColor = new Color(0.2f, 0.7f, 0.3f);
//    private Color frontSuitColor = new Color(0.7f, 0.3f, 0.9f);
//    private Color backSuitColor = new Color(0.9f, 0.8f, 0.2f);
//    private Color patternsColor = new Color(1f, 0.5f, 0.2f);
//    private Color customPatternColor = new Color(0.2f, 0.8f, 0.8f);
//    private Color stopButtonColor = new Color(0.9f, 0.3f, 0.3f);

//    // Vibration settings
//    private float vibrationInterval = 0.1f;
//    private float patternRepetitionDelay = 0.5f;

//    // Custom pattern creation
//    private string newPatternName = "My Custom Pattern";
//    private bool showCustomPatternSection = true;
//    private Vector2 scrollPosition;
//    private Vector2 customPatternsScrollPosition;
//    private Dictionary<string, float> fingerLastPlayTimes = new Dictionary<string, float>();

//    // Section foldouts
//    private bool showGlovesSection = true;
//    private bool showSuitSection = true;
//    private bool showCustomPatternsSection = true;
//    private bool showKitchenPatternsSection = true;

//    [MenuItem("Tools/bHaptics/Editor Window")]
//    public static void ShowWindow()
//    {
//        var window = GetWindow<BHapticEditorWindow>("bHaptics Tester");
//        // Komfortable Mindestbreite + -höhe
//        window.minSize = new Vector2(950f, 650f);
//        // Optional: feste Breite, nur Höhe veränderbar
//        window.maxSize = new Vector2(950f, 2000f);
//    }

//    void OnEnable()
//    {
//        // Mindestgröße beim Recompile etc. sichern
//        minSize = new Vector2(950f, 650f);

//        // Clear all lists to prevent duplicates
//        leftFingers.Clear();
//        rightFingers.Clear();
//        frontSuitAreas.Clear();
//        backSuitAreas.Clear();
//        predefinedPatterns.Clear();

//        // Left hand - Blue finger colors
//        leftFingers.Add(new Finger { Name = "Thumb", Pattern = "left_thumb", Color = new Color(0.3f, 0.5f, 1.0f) });
//        leftFingers.Add(new Finger { Name = "Index", Pattern = "left_index", Color = new Color(0.4f, 0.6f, 1.0f) });
//        leftFingers.Add(new Finger { Name = "Middle", Pattern = "left_middle", Color = new Color(0.5f, 0.7f, 1.0f) });
//        leftFingers.Add(new Finger { Name = "Ring", Pattern = "left_ring", Color = new Color(0.6f, 0.8f, 1.0f) });
//        leftFingers.Add(new Finger { Name = "Pinky", Pattern = "left_pinky", Color = new Color(0.7f, 0.9f, 1.0f) });
//        leftFingers.Add(new Finger { Name = "Palm", Pattern = "left_palm", Color = new Color(0.8f, 0.9f, 1.0f) });

//        // Right hand - Green finger colors
//        rightFingers.Add(new Finger { Name = "Thumb", Pattern = "right_thumb", Color = new Color(0.3f, 0.8f, 0.4f) });
//        rightFingers.Add(new Finger { Name = "Index", Pattern = "right_index", Color = new Color(0.4f, 0.8f, 0.5f) });
//        rightFingers.Add(new Finger { Name = "Middle", Pattern = "right_middle", Color = new Color(0.5f, 0.8f, 0.6f) });
//        rightFingers.Add(new Finger { Name = "Ring", Pattern = "right_ring", Color = new Color(0.6f, 0.8f, 0.7f) });
//        rightFingers.Add(new Finger { Name = "Pinky", Pattern = "right_pinky", Color = new Color(0.7f, 0.8f, 0.8f) });
//        rightFingers.Add(new Finger { Name = "Palm", Pattern = "right_palm", Color = new Color(0.8f, 0.9f, 0.8f) });

//        // Front suit areas - Left (Blue) and Right (Green)
//        frontSuitAreas.Add(new SuitArea { Name = "Left Up", Pattern = "suit_front_left_up", Color = new Color(0.3f, 0.5f, 1.0f) });
//        frontSuitAreas.Add(new SuitArea { Name = "Left Down", Pattern = "suit_front_left_down", Color = new Color(0.4f, 0.6f, 1.0f) });
//        frontSuitAreas.Add(new SuitArea { Name = "Right Up", Pattern = "suit_front_right_up", Color = new Color(0.3f, 0.8f, 0.4f) });
//        frontSuitAreas.Add(new SuitArea { Name = "Right Down", Pattern = "suit_front_right_down", Color = new Color(0.4f, 0.8f, 0.5f) });

//        // Back suit areas - Left (Blue) and Right (Green)
//        backSuitAreas.Add(new SuitArea { Name = "Left Up", Pattern = "suit_back_left_up", Color = new Color(0.5f, 0.7f, 1.0f) });
//        backSuitAreas.Add(new SuitArea { Name = "Left Down", Pattern = "suit_back_left_down", Color = new Color(0.6f, 0.8f, 1.0f) });
//        backSuitAreas.Add(new SuitArea { Name = "Right Up", Pattern = "suit_back_right_up", Color = new Color(0.5f, 0.8f, 0.6f) });
//        backSuitAreas.Add(new SuitArea { Name = "Right Down", Pattern = "suit_back_right_down", Color = new Color(0.6f, 0.8f, 0.7f) });

//        // Kitchen Patterns
//        predefinedPatterns.Add(new PredefinedPattern
//        {
//            Name = "Cracking Eggs",
//            Pattern = "cracking_eggs",
//            Color = new Color(1f, 0.5f, 0.2f),
//            ShowButtons = true
//        });
//        predefinedPatterns.Add(new PredefinedPattern
//        {
//            Name = "Mixer Vibration",
//            Pattern = "mixer_vibration",
//            Color = new Color(0.6f, 0.2f, 0.8f),
//            ShowButtons = true
//        });
//        predefinedPatterns.Add(new PredefinedPattern
//        {
//            Name = "Heat Right",
//            Pattern = "heat_right",
//            Color = new Color(1f, 0.3f, 0.3f),
//            ShowButtons = true
//        });
//        predefinedPatterns.Add(new PredefinedPattern
//        {
//            Name = "Heat Left",
//            Pattern = "heat_left",
//            Color = new Color(1f, 0.4f, 0.4f),
//            ShowButtons = true
//        });
//        predefinedPatterns.Add(new PredefinedPattern
//        {
//            Name = "Slicing Apple",
//            Pattern = "slicing_apple",
//            Color = new Color(0.3f, 0.8f, 0.3f),
//            ShowButtons = true
//        });

//        // Load saved custom patterns
//        LoadCustomPatterns();

//        // Initialize finger play times
//        foreach (var finger in leftFingers.Concat(rightFingers))
//        {
//            if (!fingerLastPlayTimes.ContainsKey(finger.Pattern))
//                fingerLastPlayTimes[finger.Pattern] = 0f;
//        }
//        EditorApplication.update += OnEditorUpdate;

//        // Create icons
//        CreateIcons();
//    }

//    void CreateIcons()
//    {
//        // Create hands icon
//        handsIcon = new Texture2D(32, 32);
//        for (int x = 0; x < 32; x++)
//        {
//            for (int y = 0; y < 32; y++)
//            {
//                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
//                if (dist < 12 && dist > 8)
//                {
//                    handsIcon.SetPixel(x, y, new Color(0.2f, 0.6f, 1f));
//                }
//                else
//                {
//                    handsIcon.SetPixel(x, y, Color.clear);
//                }
//            }
//        }
//        handsIcon.Apply();

//        // Create suit icon
//        suitIcon = new Texture2D(32, 32);
//        for (int x = 0; x < 32; x++)
//        {
//            for (int y = 0; y < 32; y++)
//            {
//                bool inBody = (x >= 8 && x <= 24 && y >= 6 && y <= 26) ||
//                             (x >= 12 && x <= 20 && y >= 0 && y <= 6);

//                if (inBody)
//                {
//                    suitIcon.SetPixel(x, y, new Color(0.8f, 0.3f, 0.9f));
//                }
//                else
//                {
//                    suitIcon.SetPixel(x, y, Color.clear);
//                }
//            }
//        }
//        suitIcon.Apply();

//        // Create patterns icon
//        patternsIcon = new Texture2D(32, 32);
//        for (int x = 0; x < 32; x++)
//        {
//            for (int y = 0; y < 32; y++)
//            {
//                Vector2 center = new Vector2(16, 16);
//                float dist = Vector2.Distance(new Vector2(x, y), center);

//                bool inStar = (dist < 10 && dist > 8) ||
//                             (Mathf.Abs(x - 16) < 2 && y > 6 && y < 26) ||
//                             (Mathf.Abs(y - 16) < 2 && x > 6 && x < 26) ||
//                             (Mathf.Abs(x - y) < 2 && dist < 12) ||
//                             (Mathf.Abs(x + y - 32) < 2 && dist < 12);

//                if (inStar)
//                {
//                    patternsIcon.SetPixel(x, y, new Color(1f, 0.5f, 0.2f));
//                }
//                else
//                {
//                    patternsIcon.SetPixel(x, y, Color.clear);
//                }
//            }
//        }
//        patternsIcon.Apply();

//        // Create custom patterns icon
//        customIcon = new Texture2D(32, 32);
//        for (int x = 0; x < 32; x++)
//        {
//            for (int y = 0; y < 32; y++)
//            {
//                Vector2 center = new Vector2(16, 16);
//                float dist = Vector2.Distance(new Vector2(x, y), center);

//                bool inGear = (dist < 10 && dist > 8) ||
//                             (Mathf.Abs(x - 16) < 2 && dist < 14) ||
//                             (Mathf.Abs(y - 16) < 2 && dist < 14) ||
//                             (Mathf.Abs(x - y) < 2 && dist < 12 && dist > 8) ||
//                             (Mathf.Abs(x + y - 32) < 2 && dist < 12 && dist > 8);

//                if (inGear)
//                {
//                    customIcon.SetPixel(x, y, customPatternColor);
//                }
//                else
//                {
//                    customIcon.SetPixel(x, y, Color.clear);
//                }
//            }
//        }
//        customIcon.Apply();
//    }

//    void OnDisable()
//    {
//        StopAllVibrations();
//        EditorApplication.update -= OnEditorUpdate;
//    }

//    void OnEditorUpdate()
//    {
//        if (Application.isPlaying)
//        {
//            RestartActivePatterns();
//        }
//    }

//    void RestartActivePatterns()
//    {
//        float currentTime = (float)EditorApplication.timeSinceStartup;

//        // Restart hand vibrations
//        foreach (var finger in leftFingers)
//        {
//            if (finger.Active && currentTime - finger.lastPlayTime >= vibrationInterval)
//            {
//                if (currentTime - fingerLastPlayTimes[finger.Pattern] >= vibrationInterval)
//                {
//                    PlayPattern(finger.Pattern, finger.Intensity, 0.2f);
//                    finger.lastPlayTime = currentTime;
//                    fingerLastPlayTimes[finger.Pattern] = currentTime;
//                }
//            }
//        }
//        foreach (var finger in rightFingers)
//        {
//            if (finger.Active && currentTime - finger.lastPlayTime >= vibrationInterval)
//            {
//                if (currentTime - fingerLastPlayTimes[finger.Pattern] >= vibrationInterval)
//                {
//                    PlayPattern(finger.Pattern, finger.Intensity, 0.2f);
//                    finger.lastPlayTime = currentTime;
//                    fingerLastPlayTimes[finger.Pattern] = currentTime;
//                }
//            }
//        }

//        // Restart suit vibrations
//        foreach (var area in frontSuitAreas)
//        {
//            if (area.Active && currentTime - area.lastPlayTime >= vibrationInterval)
//            {
//                PlayPattern(area.Pattern, area.Intensity, 0.2f);
//                area.lastPlayTime = currentTime;
//            }
//        }
//        foreach (var area in backSuitAreas)
//        {
//            if (area.Active && currentTime - area.lastPlayTime >= vibrationInterval)
//            {
//                PlayPattern(area.Pattern, area.Intensity, 0.2f);
//                area.lastPlayTime = currentTime;
//            }
//        }

//        // Restart pattern vibrations
//        foreach (var pattern in predefinedPatterns)
//        {
//            if (!pattern.Active) continue;

//            if (pattern.isPausing)
//            {
//                if (currentTime - pattern.lastPlayTime >= patternRepetitionDelay)
//                {
//                    pattern.isPausing = false;
//                    pattern.lastPlayTime = currentTime;
//                }
//            }
//            else
//            {
//                if (currentTime - pattern.lastPlayTime >= vibrationInterval)
//                {
//                    PlayPattern(pattern.Pattern, pattern.Intensity, 0.2f);
//                    pattern.lastPlayTime = currentTime;
//                    pattern.isPausing = true;
//                }
//            }
//        }

//        // Restart custom pattern vibrations
//        foreach (var pattern in customPatterns)
//        {
//            if (!pattern.Active) continue;

//            if (pattern.isPausing)
//            {
//                if (currentTime - pattern.lastPlayTime >= pattern.RepeatInterval)
//                {
//                    pattern.isPausing = false;
//                    pattern.lastPlayTime = currentTime;
//                }
//            }
//            else
//            {
//                if (currentTime - pattern.lastPlayTime >= vibrationInterval)
//                {
//                    PlayCustomPattern(pattern);
//                    pattern.lastPlayTime = currentTime;
//                    pattern.isPausing = true;
//                }
//            }
//        }
//    }

//    void LoadLogo()
//    {
//        if (logoTexture == null)
//        {
//            string[] guids = AssetDatabase.FindAssets("bhaptics logo t:Texture");
//            if (guids.Length == 0)
//                guids = AssetDatabase.FindAssets("bhaptics t:Texture");
//            if (guids.Length == 0)
//                guids = AssetDatabase.FindAssets("bHaptics t:Texture");

//            if (guids.Length > 0)
//            {
//                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
//                logoTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
//            }

//            if (logoTexture == null)
//            {
//                logoTexture = CreateDefaultLogo();
//            }
//        }
//    }

//    Texture2D CreateDefaultLogo()
//    {
//        int size = 256;
//        Texture2D tex = new Texture2D(size, size);
//        Vector2 center = new Vector2(size / 2, size / 2);
//        float maxRadius = size / 2 - 10;

//        for (int x = 0; x < size; x++)
//        {
//            for (int y = 0; y < size; y++)
//            {
//                Vector2 point = new Vector2(x, y);
//                float distance = Vector2.Distance(point, center);

//                if (distance < maxRadius)
//                {
//                    float normalizedDist = distance / maxRadius;
//                    Color color;

//                    if (normalizedDist < 0.2f)
//                    {
//                        color = Color.Lerp(Color.Lerp(leftHandColor, rightHandColor, 0.5f),
//                                          Color.Lerp(frontSuitColor, backSuitColor, 0.5f), 0.5f);
//                    }
//                    else if (normalizedDist < 0.4f)
//                    {
//                        color = leftHandColor;
//                    }
//                    else if (normalizedDist < 0.6f)
//                    {
//                        color = rightHandColor;
//                    }
//                    else if (normalizedDist < 0.8f)
//                    {
//                        color = frontSuitColor;
//                    }
//                    else
//                    {
//                        color = backSuitColor;
//                    }

//                    float alpha = 1f - Mathf.Clamp01((distance - (maxRadius - 20)) / 20f);
//                    color.a = alpha;
//                    tex.SetPixel(x, y, color);
//                }
//                else
//                {
//                    tex.SetPixel(x, y, Color.clear);
//                }
//            }
//        }
//        tex.Apply();
//        return tex;
//    }

//    void OnGUI()
//    {
//        LoadLogo();

//        scrollPosition = EditorGUILayout.BeginScrollView(
//            scrollPosition, false, false, GUILayout.ExpandWidth(true));

//        // ================= HEADER =================
//        EditorGUILayout.BeginVertical("box");
//        EditorGUILayout.BeginHorizontal();

//        if (logoTexture != null)
//        {
//            GUILayout.Label(logoTexture, GUILayout.Width(120), GUILayout.Height(120));
//        }

//        EditorGUILayout.BeginVertical();
//        GUILayout.Space(15);

//        GUIStyle titleStyle = new GUIStyle(EditorStyles.largeLabel);
//        titleStyle.fontSize = 24;
//        titleStyle.fontStyle = FontStyle.Bold;
//        titleStyle.alignment = TextAnchor.MiddleLeft;
//        GUILayout.Label("bHaptics Tester", titleStyle, GUILayout.Height(40));

//        GUIStyle subtitleStyle = new GUIStyle(EditorStyles.miniLabel);
//        subtitleStyle.fontSize = 14;
//        subtitleStyle.alignment = TextAnchor.MiddleLeft;
//        subtitleStyle.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
//        GUILayout.Label("Full Body Haptic Feedback Testing Tool", subtitleStyle);

//        GUILayout.Space(15);
//        EditorGUILayout.EndVertical();

//        EditorGUILayout.EndHorizontal();
//        EditorGUILayout.EndVertical();

//        GUILayout.Space(15);

//        if (!Application.isPlaying)
//        {
//            EditorGUILayout.HelpBox("Enter Play Mode to test vibrations", MessageType.Warning);
//            GUILayout.Space(10);
//        }

//        // ================= GLOVES SECTION (Foldout) =================
//        showGlovesSection = EditorGUILayout.BeginFoldoutHeaderGroup(
//            showGlovesSection,
//            new GUIContent("  GLOVES", handsIcon)
//        );

//        if (showGlovesSection)
//        {
//            GUILayout.Space(5);
//            EditorGUILayout.BeginVertical("box");

//            EditorGUILayout.BeginHorizontal();
//            EditorGUILayout.BeginVertical(GUILayout.MinWidth(300));
//            DrawHandGroup("LEFT HAND", leftFingers, true);
//            EditorGUILayout.EndVertical();

//            GUILayout.Space(15);

//            EditorGUILayout.BeginVertical(GUILayout.MinWidth(300));
//            DrawHandGroup("RIGHT HAND", rightFingers, false);
//            EditorGUILayout.EndVertical();
//            EditorGUILayout.EndHorizontal();

//            GUILayout.Space(10);

//            // Hands Control Buttons
//            EditorGUILayout.BeginHorizontal();
//            if (GUILayout.Button("STOP HANDS VIBRATIONS", GUILayout.Height(35)))
//            {
//                StopHandsVibrations();
//            }
//            GUI.enabled = Application.isPlaying;
//            if (GUILayout.Button("TEST ACTIVE HANDS", GUILayout.Height(35)))
//            {
//                TestActiveHands();
//            }
//            GUI.enabled = true;
//            EditorGUILayout.EndHorizontal();

//            EditorGUILayout.EndVertical();
//        }
//        EditorGUILayout.EndFoldoutHeaderGroup();

//        GUILayout.Space(15);

//        // ================= SUIT SECTION (Foldout) =================
//        showSuitSection = EditorGUILayout.BeginFoldoutHeaderGroup(
//            showSuitSection,
//            new GUIContent("  SUIT", suitIcon)
//        );

//        if (showSuitSection)
//        {
//            GUILayout.Space(5);
//            EditorGUILayout.BeginVertical("box");

//            // Front Suit
//            EditorGUILayout.LabelField("FRONT", EditorStyles.boldLabel);
//            EditorGUILayout.BeginHorizontal();
//            EditorGUILayout.BeginVertical(GUILayout.MinWidth(300));
//            DrawSuitGroup("LEFT SIDE", frontSuitAreas.FindAll(a => a.Name.Contains("Left")), true, true);
//            EditorGUILayout.EndVertical();

//            GUILayout.Space(15);

//            EditorGUILayout.BeginVertical(GUILayout.MinWidth(300));
//            DrawSuitGroup("RIGHT SIDE", frontSuitAreas.FindAll(a => a.Name.Contains("Right")), false, true);
//            EditorGUILayout.EndVertical();
//            EditorGUILayout.EndHorizontal();

//            GUILayout.Space(15);

//            // Back Suit
//            EditorGUILayout.LabelField("BACK", EditorStyles.boldLabel);
//            EditorGUILayout.BeginHorizontal();
//            EditorGUILayout.BeginVertical(GUILayout.MinWidth(300));
//            DrawSuitGroup("LEFT SIDE", backSuitAreas.FindAll(a => a.Name.Contains("Left")), true, false);
//            EditorGUILayout.EndVertical();

//            GUILayout.Space(15);

//            EditorGUILayout.BeginVertical(GUILayout.MinWidth(300));
//            DrawSuitGroup("RIGHT SIDE", backSuitAreas.FindAll(a => a.Name.Contains("Right")), false, false);
//            EditorGUILayout.EndVertical();
//            EditorGUILayout.EndHorizontal();

//            GUILayout.Space(10);

//            // Suit Control Buttons
//            EditorGUILayout.BeginHorizontal();
//            if (GUILayout.Button("STOP SUIT VIBRATIONS", GUILayout.Height(35)))
//            {
//                StopSuitVibrations();
//            }
//            GUI.enabled = Application.isPlaying;
//            if (GUILayout.Button("TEST ACTIVE SUIT", GUILayout.Height(35)))
//            {
//                TestActiveSuit();
//            }
//            GUI.enabled = true;
//            EditorGUILayout.EndHorizontal();

//            EditorGUILayout.EndVertical();
//        }
//        EditorGUILayout.EndFoldoutHeaderGroup();

//        GUILayout.Space(15);

//        // ================= CUSTOM PATTERNS SECTION (Foldout) =================
//        showCustomPatternsSection = EditorGUILayout.BeginFoldoutHeaderGroup(
//            showCustomPatternsSection,
//            new GUIContent("  CUSTOM PATTERNS", customIcon)
//        );

//        if (showCustomPatternsSection)
//        {
//            GUILayout.Space(5);

//            // --- Custom Pattern Creation Section ---
//            EditorGUILayout.BeginVertical("box");
//            EditorGUILayout.BeginHorizontal();

//            GUIStyle foldoutStyle = new GUIStyle(EditorStyles.foldout);
//            foldoutStyle.fontSize = 14;
//            foldoutStyle.fontStyle = FontStyle.Bold;
//            showCustomPatternSection = EditorGUILayout.Foldout(
//                showCustomPatternSection,
//                "CREATE NEW CUSTOM PATTERN",
//                true,
//                foldoutStyle);

//            EditorGUILayout.EndHorizontal();

//            if (showCustomPatternSection)
//            {
//                GUILayout.Space(15);

//                // Pattern Name
//                EditorGUILayout.BeginHorizontal();
//                GUIStyle labelStyle = new GUIStyle(EditorStyles.label);
//                labelStyle.fontSize = 12;
//                labelStyle.fontStyle = FontStyle.Bold;
//                GUILayout.Label("Pattern Name:", labelStyle, GUILayout.Width(100));
//                newPatternName = EditorGUILayout.TextField(newPatternName, GUILayout.Height(25));
//                EditorGUILayout.EndHorizontal();

//                GUILayout.Space(15);

//                // Repeat Interval (lokale Variable, wie im Original)
//                EditorGUILayout.BeginHorizontal();
//                GUILayout.Label("Repeat Interval:", labelStyle, GUILayout.Width(100));
//                float newRepeatInterval = EditorGUILayout.Slider(1.0f, 0.1f, 5.0f, GUILayout.Width(200), GUILayout.Height(20));
//                GUIStyle valueStyle = new GUIStyle(EditorStyles.label);
//                valueStyle.fontSize = 12;
//                valueStyle.fontStyle = FontStyle.Bold;
//                valueStyle.normal.textColor = customPatternColor;
//                GUILayout.Label($"{newRepeatInterval:F1}s", valueStyle, GUILayout.Width(40));
//                EditorGUILayout.EndHorizontal();

//                GUILayout.Space(20);

//                // Buttons
//                EditorGUILayout.BeginHorizontal();
//                GUILayout.FlexibleSpace();
//                if (GUILayout.Button("SAVE CURRENT ACTIVE ITEMS", GUILayout.Width(220), GUILayout.Height(35)))
//                {
//                    SaveCurrentActiveAsCustomPattern(newRepeatInterval);
//                }

//                GUILayout.Space(20);

//                if (GUILayout.Button("CLEAR ALL ACTIVE", GUILayout.Width(180), GUILayout.Height(35)))
//                {
//                    ClearAllActive();
//                }
//                GUILayout.FlexibleSpace();
//                EditorGUILayout.EndHorizontal();

//                GUILayout.Space(10);

//                // Summary
//                int activeFingers = leftFingers.Count(f => f.Active) + rightFingers.Count(f => f.Active);
//                int activeSuitAreas = frontSuitAreas.Count(a => a.Active) + backSuitAreas.Count(a => a.Active);

//                if (activeFingers + activeSuitAreas > 0)
//                {
//                    GUIStyle infoStyle = new GUIStyle(EditorStyles.helpBox);
//                    infoStyle.fontSize = 11;
//                    infoStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
//                    EditorGUILayout.LabelField(
//                        $"Will save: {activeFingers} fingers and {activeSuitAreas} suit areas with {newRepeatInterval:F1}s repeat interval",
//                        infoStyle);
//                }
//                else
//                {
//                    GUIStyle warningStyle = new GUIStyle(EditorStyles.helpBox);
//                    warningStyle.fontSize = 11;
//                    warningStyle.normal.textColor = new Color(1f, 0.8f, 0.2f);
//                    EditorGUILayout.LabelField(
//                        "No active items to save. Check items above first.",
//                        warningStyle);
//                }

//                GUILayout.Space(10);
//            }
//            EditorGUILayout.EndVertical();

//            GUILayout.Space(20);

//            // --- Custom Patterns List ---
//            EditorGUILayout.BeginVertical("box");
//            GUIStyle customPatternsHeaderStyle = new GUIStyle(EditorStyles.boldLabel);
//            customPatternsHeaderStyle.alignment = TextAnchor.MiddleCenter;
//            customPatternsHeaderStyle.fontSize = 16;
//            customPatternsHeaderStyle.normal.textColor = customPatternColor;
//            GUILayout.Label($"SAVED CUSTOM PATTERNS ({customPatterns.Count})", customPatternsHeaderStyle);
//            GUILayout.Space(15);

//            if (customPatterns.Count == 0)
//            {
//                GUIStyle emptyStyle = new GUIStyle(EditorStyles.helpBox);
//                emptyStyle.fontSize = 12;
//                emptyStyle.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
//                emptyStyle.alignment = TextAnchor.MiddleCenter;
//                EditorGUILayout.LabelField(
//                    "No custom patterns saved yet.\nCheck items above and click 'SAVE CURRENT ACTIVE ITEMS' to create one.",
//                    emptyStyle,
//                    GUILayout.Height(60));
//            }
//            else
//            {
//                customPatternsScrollPosition = EditorGUILayout.BeginScrollView(
//                    customPatternsScrollPosition,
//                    GUILayout.Height(Mathf.Min(customPatterns.Count * 120, 500)));

//                for (int i = 0; i < customPatterns.Count; i++)
//                {
//                    DrawCustomPatternControl(customPatterns[i], i);
//                }

//                EditorGUILayout.EndScrollView();
//            }
//            EditorGUILayout.EndVertical();

//            GUILayout.Space(15);

//            // Custom Patterns Control Buttons
//            EditorGUILayout.BeginHorizontal();
//            if (GUILayout.Button("STOP CUSTOM PATTERNS", GUILayout.Height(35)))
//            {
//                StopCustomPatternsVibrations();
//            }
//            GUI.enabled = Application.isPlaying;
//            if (GUILayout.Button("TEST ACTIVE CUSTOM PATTERNS", GUILayout.Height(35)))
//            {
//                TestActiveCustomPatterns();
//            }
//            GUI.enabled = true;
//            EditorGUILayout.EndHorizontal();
//        }
//        EditorGUILayout.EndFoldoutHeaderGroup();

//        GUILayout.Space(15);

//        // ================= KITCHEN PATTERNS SECTION (Foldout) =================
//        showKitchenPatternsSection = EditorGUILayout.BeginFoldoutHeaderGroup(
//            showKitchenPatternsSection,
//            new GUIContent("  KITCHEN PATTERNS", patternsIcon)
//        );

//        if (showKitchenPatternsSection)
//        {
//            GUILayout.Space(5);

//            EditorGUILayout.BeginVertical("box");
//            GUIStyle patternsHeaderStyle = new GUIStyle(EditorStyles.boldLabel);
//            patternsHeaderStyle.alignment = TextAnchor.MiddleCenter;
//            patternsHeaderStyle.fontSize = 14;
//            patternsHeaderStyle.normal.textColor = patternsColor;
//            GUILayout.Label("PREDEFINED KITCHEN PATTERNS", patternsHeaderStyle);
//            GUILayout.Space(10);

//            foreach (var pattern in predefinedPatterns)
//            {
//                DrawPatternControl(pattern);
//            }
//            EditorGUILayout.EndVertical();

//            GUILayout.Space(10);

//            // Kitchen Patterns Control Buttons
//            EditorGUILayout.BeginHorizontal();
//            if (GUILayout.Button("STOP KITCHEN PATTERNS", GUILayout.Height(35)))
//            {
//                StopPatternsVibrations();
//            }
//            GUI.enabled = Application.isPlaying;
//            if (GUILayout.Button("TEST ACTIVE KITCHEN PATTERNS", GUILayout.Height(35)))
//            {
//                TestActivePatterns();
//            }
//            GUI.enabled = true;
//            EditorGUILayout.EndHorizontal();
//        }
//        EditorGUILayout.EndFoldoutHeaderGroup();

//        GUILayout.Space(20);

//        // ================= GLOBAL STOP + INFO =================
//        EditorGUILayout.BeginHorizontal();
//        Color originalColor = GUI.color;
//        GUI.color = stopButtonColor;
//        GUIStyle stopStyle = new GUIStyle(GUI.skin.button);
//        stopStyle.fontSize = 14;
//        stopStyle.fontStyle = FontStyle.Bold;
//        if (GUILayout.Button("⏹ STOP ALL VIBRATIONS", stopStyle, GUILayout.Height(45)))
//        {
//            GUI.color = originalColor;
//            StopAllVibrations();
//        }
//        else
//        {
//            GUI.color = originalColor;
//        }
//        EditorGUILayout.EndHorizontal();

//        GUILayout.Space(15);

//        EditorGUILayout.HelpBox(
//            "• Check areas to activate continuous vibration\n" +
//            "• Adjust intensity with sliders (0-100%)\n" +
//            "• Vibrations run continuously until unchecked\n" +
//            "• Use section buttons for targeted control\n" +
//            "• For patterns: Use Test Once for single play, Continuous for repeating\n" +
//            "• Only one pattern can run at a time\n" +
//            "• Patterns have 0.5s spacing between repetitions\n" +
//            "• CUSTOM PATTERNS: Check items above, set repeat interval, name your pattern, and click 'SAVE CURRENT ACTIVE ITEMS'\n" +
//            "• Each element in custom patterns can have individual duration settings",
//            MessageType.Info);

//        EditorGUILayout.EndScrollView();
//    }

//    void SaveCurrentActiveAsCustomPattern(float repeatInterval)
//    {
//        if (string.IsNullOrEmpty(newPatternName))
//        {
//            EditorUtility.DisplayDialog("Error", "Please enter a pattern name.", "OK");
//            return;
//        }

//        if (customPatterns.Any(p => p.Name == newPatternName))
//        {
//            if (!EditorUtility.DisplayDialog("Warning",
//                $"Pattern '{newPatternName}' already exists. Overwrite?",
//                "Yes", "No"))
//            {
//                return;
//            }

//            customPatterns.RemoveAll(p => p.Name == newPatternName);
//        }

//        var customPattern = new CustomPattern
//        {
//            Name = newPatternName,
//            Color = Color.HSVToRGB(Random.Range(0f, 1f), 0.7f, 0.9f),
//            RepeatInterval = repeatInterval
//        };

//        // Add active fingers
//        foreach (var finger in leftFingers.Concat(rightFingers))
//        {
//            if (finger.Active)
//            {
//                customPattern.Elements.Add(new CustomPatternElement
//                {
//                    Name = finger.Name,
//                    Pattern = finger.Pattern,
//                    Intensity = finger.Intensity,
//                    Duration = 0.2f,
//                    IsSuitArea = false
//                });
//            }
//        }

//        // Add active suit areas
//        foreach (var area in frontSuitAreas.Concat(backSuitAreas))
//        {
//            if (area.Active)
//            {
//                customPattern.Elements.Add(new CustomPatternElement
//                {
//                    Name = area.Name,
//                    Pattern = area.Pattern,
//                    Intensity = area.Intensity,
//                    Duration = 0.2f,
//                    IsSuitArea = true
//                });
//            }
//        }

//        if (customPattern.Elements.Count == 0)
//        {
//            EditorUtility.DisplayDialog("Error", "No active items to save. Please check at least one finger or suit area.", "OK");
//            return;
//        }

//        customPatterns.Add(customPattern);
//        SaveCustomPatterns();

//        Debug.Log($"Saved custom pattern: {newPatternName} with {customPattern.Elements.Count} elements and {repeatInterval:F1}s repeat interval");

//        newPatternName = "My Custom Pattern " + (customPatterns.Count + 1);
//    }

//    void ClearAllActive()
//    {
//        foreach (var finger in leftFingers.Concat(rightFingers))
//        {
//            finger.Active = false;
//        }

//        foreach (var area in frontSuitAreas.Concat(backSuitAreas))
//        {
//            area.Active = false;
//        }

//        Debug.Log("Cleared all active items");
//    }

//    void DrawCustomPatternControl(CustomPattern pattern, int index)
//    {
//        EditorGUILayout.BeginVertical("box");

//        // Header with pattern name
//        EditorGUILayout.BeginHorizontal();

//        GUIStyle patternNameStyle = new GUIStyle(EditorStyles.boldLabel);
//        patternNameStyle.fontSize = 14;
//        patternNameStyle.normal.textColor = pattern.Color;
//        GUILayout.Label(pattern.Name, patternNameStyle, GUILayout.Width(220));

//        GUILayout.FlexibleSpace();

//        GUIStyle infoStyle = new GUIStyle(EditorStyles.miniLabel);
//        infoStyle.fontSize = 10;
//        infoStyle.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
//        GUILayout.Label($"{pattern.Elements.Count} elements • {pattern.RepeatInterval:F1}s", infoStyle, GUILayout.Width(120));

//        if (GUILayout.Button("✕", GUILayout.Width(25), GUILayout.Height(25)))
//        {
//            if (EditorUtility.DisplayDialog("Delete Pattern",
//                $"Are you sure you want to delete '{pattern.Name}'?",
//                "Yes", "No"))
//            {
//                customPatterns.RemoveAt(index);
//                SaveCustomPatterns();
//                return;
//            }
//        }

//        EditorGUILayout.EndHorizontal();

//        GUILayout.Space(8);

//        // Repeat interval slider
//        EditorGUILayout.BeginHorizontal();
//        GUILayout.Label("Repeat:", GUILayout.Width(60));
//        float newInterval = EditorGUILayout.Slider(pattern.RepeatInterval, 0.1f, 5.0f, GUILayout.Width(150));
//        GUILayout.Label($"{newInterval:F1}s", GUILayout.Width(40));

//        if (Mathf.Abs(newInterval - pattern.RepeatInterval) > 0.01f)
//        {
//            pattern.RepeatInterval = newInterval;
//            SaveCustomPatterns();
//        }
//        EditorGUILayout.EndHorizontal();

//        GUILayout.Space(8);

//        // Pattern control buttons
//        EditorGUILayout.BeginHorizontal();

//        GUI.enabled = Application.isPlaying;
//        if (GUILayout.Button("Test Once", GUILayout.Width(90), GUILayout.Height(26)))
//        {
//            StopOtherCustomPatterns(pattern);
//            PlayCustomPattern(pattern);
//            pattern.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//            Debug.Log($"Playing custom pattern once: {pattern.Name}");
//        }
//        GUI.enabled = true;

//        GUILayout.Space(5);

//        Color originalColor = GUI.color;
//        if (pattern.Active)
//        {
//            GUI.color = stopButtonColor;
//        }

//        string continuousButtonText = pattern.Active ? "Stop" : "Continuous";
//        if (GUILayout.Button(continuousButtonText, GUILayout.Width(90), GUILayout.Height(26)))
//        {
//            if (!pattern.Active)
//            {
//                StopOtherCustomPatterns(pattern);
//                pattern.isPausing = false;
//                pattern.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//            }

//            pattern.Active = !pattern.Active;

//            if (!pattern.Active && Application.isPlaying)
//            {
//                Debug.Log($"Stopped continuous custom pattern: {pattern.Name}");
//                pattern.isPausing = false;
//            }
//            else if (pattern.Active && Application.isPlaying)
//            {
//                Debug.Log($"Started continuous custom pattern: {pattern.Name} with {pattern.RepeatInterval:F1}s spacing");
//                PlayCustomPattern(pattern);
//                pattern.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//                pattern.isPausing = true;
//            }
//        }

//        GUI.color = originalColor;

//        GUILayout.FlexibleSpace();

//        if (GUILayout.Button("Edit Elements", GUILayout.Width(100), GUILayout.Height(26)))
//        {
//            ShowPatternDetails(pattern);
//        }

//        EditorGUILayout.EndHorizontal();

//        EditorGUILayout.EndVertical();

//        GUILayout.Space(8);
//    }

//    void ShowPatternDetails(CustomPattern pattern)
//    {
//        var window = EditorWindow.GetWindow<CustomPatternEditorWindow>(true, $"Edit: {pattern.Name}");
//        window.Initialize(pattern, this);
//    }

//    void PlayCustomPattern(CustomPattern pattern)
//    {
//        foreach (var element in pattern.Elements)
//        {
//            PlayPattern(element.Pattern, element.Intensity, element.Duration);
//        }
//    }

//    void StopOtherCustomPatterns(CustomPattern currentPattern)
//    {
//        foreach (var pattern in customPatterns)
//        {
//            if (pattern != currentPattern && pattern.Active)
//            {
//                pattern.Active = false;
//                pattern.isPausing = false;
//                if (Application.isPlaying)
//                {
//                    Debug.Log($"Stopped other custom pattern: {pattern.Name}");
//                }
//            }
//        }
//    }

//    void SaveCustomPatterns()
//    {
//        string json = JsonUtility.ToJson(new CustomPatternsWrapper { patterns = customPatterns });
//        EditorPrefs.SetString("BHaptics_CustomPatterns", json);
//    }

//    void LoadCustomPatterns()
//    {
//        string json = EditorPrefs.GetString("BHaptics_CustomPatterns", "");
//        if (!string.IsNullOrEmpty(json))
//        {
//            try
//            {
//                var wrapper = JsonUtility.FromJson<CustomPatternsWrapper>(json);
//                customPatterns = wrapper.patterns ?? new List<CustomPattern>();
//            }
//            catch
//            {
//                customPatterns = new List<CustomPattern>();
//            }
//        }
//    }

//    [System.Serializable]
//    class CustomPatternsWrapper
//    {
//        public List<CustomPattern> patterns;
//    }

//    void DrawSectionTitle(string title, Texture2D icon)
//    {
//        EditorGUILayout.BeginVertical("box");
//        EditorGUILayout.BeginHorizontal();

//        if (icon != null)
//        {
//            GUILayout.Label(icon, GUILayout.Width(32), GUILayout.Height(32));
//        }

//        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
//        titleStyle.fontSize = 18;
//        titleStyle.alignment = TextAnchor.MiddleLeft;
//        titleStyle.normal.textColor = Color.white;
//        GUILayout.Label(title, titleStyle, GUILayout.Height(32));

//        EditorGUILayout.EndHorizontal();
//        EditorGUILayout.EndVertical();
//        GUILayout.Space(10);
//    }

//    void DrawHandGroup(string handName, List<Finger> fingers, bool isLeftHand)
//    {
//        EditorGUILayout.BeginVertical("box");
//        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel);
//        headerStyle.alignment = TextAnchor.MiddleCenter;
//        headerStyle.fontSize = 14;
//        headerStyle.normal.textColor = isLeftHand ? leftHandColor : rightHandColor;
//        GUILayout.Label(handName, headerStyle);
//        GUILayout.Space(8);

//        foreach (var finger in fingers)
//        {
//            DrawAreaControl(finger, isLeftHand ? leftHandColor : rightHandColor);
//        }
//        EditorGUILayout.EndVertical();
//    }

//    void DrawSuitGroup(string groupName, List<SuitArea> areas, bool isLeft, bool isFront)
//    {
//        EditorGUILayout.BeginVertical("box");
//        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel);
//        headerStyle.alignment = TextAnchor.MiddleCenter;
//        headerStyle.fontSize = 12;
//        headerStyle.normal.textColor = isLeft ? leftHandColor : rightHandColor;
//        GUILayout.Label(groupName, headerStyle);
//        GUILayout.Space(5);

//        foreach (var area in areas)
//        {
//            DrawAreaControl(area, isLeft ? leftHandColor : rightHandColor);
//        }
//        EditorGUILayout.EndVertical();
//    }

//    void DrawPatternControl(PredefinedPattern pattern)
//    {
//        EditorGUILayout.BeginVertical("box");
//        EditorGUILayout.BeginHorizontal();

//        GUILayout.Label(pattern.Name, GUILayout.Width(140));

//        GUILayout.FlexibleSpace();

//        if (pattern.ShowButtons)
//        {
//            GUI.enabled = Application.isPlaying;
//            if (GUILayout.Button("Test Once", GUILayout.Width(80), GUILayout.Height(22)))
//            {
//                StopOtherPatterns(pattern);
//                PlayPattern(pattern.Pattern, 1f, 0.2f);
//                pattern.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//                Debug.Log($"Playing pattern once: {pattern.Pattern}");
//            }
//            GUI.enabled = true;

//            GUILayout.Space(5);

//            Color originalColor = GUI.color;
//            if (pattern.Active)
//            {
//                GUI.color = stopButtonColor;
//            }

//            string continuousButtonText = pattern.Active ? "Stop" : "Continuous";
//            if (GUILayout.Button(continuousButtonText, GUILayout.Width(80), GUILayout.Height(22)))
//            {
//                if (!pattern.Active)
//                {
//                    StopOtherPatterns(pattern);
//                    pattern.isPausing = false;
//                    pattern.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//                }

//                pattern.Active = !pattern.Active;

//                if (!pattern.Active && Application.isPlaying)
//                {
//                    Debug.Log($"Stopped continuous pattern: {pattern.Pattern}");
//                    pattern.isPausing = false;
//                }
//                else if (pattern.Active && Application.isPlaying)
//                {
//                    Debug.Log($"Started continuous pattern: {pattern.Pattern} with {patternRepetitionDelay}s spacing");
//                    PlayPattern(pattern.Pattern, 1f, 0.2f);
//                    pattern.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//                    pattern.isPausing = true;
//                }
//            }

//            GUI.color = originalColor;
//        }
//        else
//        {
//            DrawAreaControl(pattern, pattern.Color);
//        }

//        EditorGUILayout.EndHorizontal();
//        EditorGUILayout.EndVertical();
//    }

//    void StopOtherPatterns(PredefinedPattern currentPattern)
//    {
//        foreach (var pattern in predefinedPatterns)
//        {
//            if (pattern != currentPattern && pattern.Active)
//            {
//                pattern.Active = false;
//                pattern.isPausing = false;
//                if (Application.isPlaying)
//                {
//                    Debug.Log($"Stopped other pattern: {pattern.Pattern}");
//                }
//            }
//        }
//    }

//    void DrawAreaControl<T>(T area, Color textColor) where T : class
//    {
//        string name = "";
//        string pattern = "";
//        bool active = false;
//        float intensity = 1f;
//        Color color = Color.white;
//        System.Action<bool, float> setActiveAndIntensity = null;

//        if (area is Finger finger)
//        {
//            name = finger.Name;
//            pattern = finger.Pattern;
//            active = finger.Active;
//            intensity = finger.Intensity;
//            color = finger.Color;
//            setActiveAndIntensity = (newActive, newIntensity) =>
//            {
//                finger.Active = newActive;
//                finger.Intensity = newIntensity;
//            };
//        }
//        else if (area is SuitArea suitArea)
//        {
//            name = suitArea.Name;
//            pattern = suitArea.Pattern;
//            active = suitArea.Active;
//            intensity = suitArea.Intensity;
//            color = suitArea.Color;
//            setActiveAndIntensity = (newActive, newIntensity) =>
//            {
//                suitArea.Active = newActive;
//                suitArea.Intensity = newIntensity;
//            };
//        }
//        else if (area is PredefinedPattern predefinedPattern)
//        {
//            name = predefinedPattern.Name;
//            pattern = predefinedPattern.Pattern;
//            active = predefinedPattern.Active;
//            intensity = predefinedPattern.Intensity;
//            color = predefinedPattern.Color;
//            setActiveAndIntensity = (newActive, newIntensity) =>
//            {
//                predefinedPattern.Active = newActive;
//                predefinedPattern.Intensity = newIntensity;
//            };
//        }

//        EditorGUILayout.BeginVertical("box");
//        EditorGUILayout.BeginHorizontal();

//        Rect toggleRect = GUILayoutUtility.GetRect(120, 22);
//        Color originalColor = GUI.color;
//        Color bgColor = color * 0.8f;
//        GUI.color = bgColor;
//        GUI.Box(new Rect(toggleRect.x - 2, toggleRect.y - 1, toggleRect.width + 4, toggleRect.height + 2), "");
//        GUI.color = originalColor;

//        bool previousActive = active;
//        bool newActive = EditorGUI.ToggleLeft(toggleRect, name, active);

//        if (previousActive && !newActive && Application.isPlaying)
//        {
//            Debug.Log($"Stopped pattern: {pattern}");
//        }

//        GUILayout.FlexibleSpace();
//        EditorGUILayout.BeginVertical();
//        GUILayout.Space(4);
//        float newIntensity = EditorGUILayout.Slider(intensity, 0f, 1f, GUILayout.Width(140));

//        if (Mathf.Abs(newIntensity - intensity) > 0.01f && newActive && Application.isPlaying)
//        {
//            setActiveAndIntensity(newActive, newIntensity);
//            PlayPattern(pattern, newIntensity, 0.2f);
//            if (area is Finger fingerObj)
//            {
//                fingerObj.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//                fingerLastPlayTimes[fingerObj.Pattern] = (float)EditorApplication.timeSinceStartup;
//            }
//            if (area is SuitArea suitObj) suitObj.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//            if (area is PredefinedPattern patternObj) patternObj.lastPlayTime = (float)EditorApplication.timeSinceStartup;
//        }
//        else
//        {
//            setActiveAndIntensity(newActive, newIntensity);
//        }
//        EditorGUILayout.EndVertical();

//        GUIStyle percentageStyle = new GUIStyle(EditorStyles.label);
//        percentageStyle.normal.textColor = textColor;
//        percentageStyle.fontStyle = FontStyle.Bold;
//        percentageStyle.alignment = TextAnchor.MiddleRight;
//        percentageStyle.fontSize = 11;
//        GUILayout.Label($"{(newIntensity * 100):F0}%", percentageStyle, GUILayout.Width(45));

//        EditorGUILayout.EndHorizontal();
//        EditorGUILayout.EndVertical();
//    }

//    void TestActiveHands()
//    {
//        float currentTime = (float)EditorApplication.timeSinceStartup;
//        foreach (var finger in leftFingers)
//        {
//            if (finger.Active)
//            {
//                PlayPattern(finger.Pattern, finger.Intensity, 0.2f);
//                finger.lastPlayTime = currentTime;
//                fingerLastPlayTimes[finger.Pattern] = currentTime;
//            }
//        }
//        foreach (var finger in rightFingers)
//        {
//            if (finger.Active)
//            {
//                PlayPattern(finger.Pattern, finger.Intensity, 0.2f);
//                finger.lastPlayTime = currentTime;
//                fingerLastPlayTimes[finger.Pattern] = currentTime;
//            }
//        }
//        Debug.Log("Testing active hands");
//    }

//    void TestActiveSuit()
//    {
//        float currentTime = (float)EditorApplication.timeSinceStartup;
//        foreach (var area in frontSuitAreas)
//        {
//            if (area.Active)
//            {
//                PlayPattern(area.Pattern, area.Intensity, 0.2f);
//                area.lastPlayTime = currentTime;
//            }
//        }
//        foreach (var area in backSuitAreas)
//        {
//            if (area.Active)
//            {
//                PlayPattern(area.Pattern, area.Intensity, 0.2f);
//                area.lastPlayTime = currentTime;
//            }
//        }
//        Debug.Log("Testing active suit areas");
//    }

//    void TestActivePatterns()
//    {
//        float currentTime = (float)EditorApplication.timeSinceStartup;
//        foreach (var pattern in predefinedPatterns)
//        {
//            if (pattern.Active)
//            {
//                PlayPattern(pattern.Pattern, pattern.Intensity, 0.2f);
//                pattern.lastPlayTime = currentTime;
//            }
//        }
//        Debug.Log("Testing active patterns");
//    }

//    void TestActiveCustomPatterns()
//    {
//        float currentTime = (float)EditorApplication.timeSinceStartup;
//        foreach (var pattern in customPatterns)
//        {
//            if (pattern.Active)
//            {
//                PlayCustomPattern(pattern);
//                pattern.lastPlayTime = currentTime;
//            }
//        }
//        Debug.Log("Testing active custom patterns");
//    }

//    void StopHandsVibrations()
//    {
//        foreach (var finger in leftFingers)
//        {
//            finger.Active = false;
//        }
//        foreach (var finger in rightFingers)
//        {
//            finger.Active = false;
//        }
//        Debug.Log("Stopped all hand vibrations");
//    }

//    void StopSuitVibrations()
//    {
//        foreach (var area in frontSuitAreas)
//        {
//            area.Active = false;
//        }
//        foreach (var area in backSuitAreas)
//        {
//            area.Active = false;
//        }
//        Debug.Log("Stopped all suit vibrations");
//    }

//    void StopPatternsVibrations()
//    {
//        foreach (var pattern in predefinedPatterns)
//        {
//            pattern.Active = false;
//            pattern.isPausing = false;
//        }
//        Debug.Log("Stopped all patterns vibrations");
//    }

//    void StopCustomPatternsVibrations()
//    {
//        foreach (var pattern in customPatterns)
//        {
//            pattern.Active = false;
//            pattern.isPausing = false;
//        }
//        Debug.Log("Stopped all custom patterns vibrations");
//    }

//    void StopAllVibrations()
//    {
//        BhapticsLibrary.StopAll();
//        StopHandsVibrations();
//        StopSuitVibrations();
//        StopPatternsVibrations();
//        StopCustomPatternsVibrations();
//        Debug.Log("Stopped all vibrations");
//    }

//    void PlayPattern(string patternName, float intensity, float duration)
//    {
//        BhapticsLibrary.PlayParam(patternName, intensity, duration, 0f, 0f);
//    }

//    // Editor window for editing custom pattern elements
//    class CustomPatternEditorWindow : EditorWindow
//    {
//        private CustomPattern pattern;
//        private BHapticEditorWindow mainWindow;
//        private Vector2 scrollPosition;

//        public void Initialize(CustomPattern pattern, BHapticEditorWindow mainWindow)
//        {
//            this.pattern = pattern;
//            this.mainWindow = mainWindow;
//            minSize = new Vector2(450, 600);
//        }

//        void OnGUI()
//        {
//            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
//            titleStyle.fontSize = 16;
//            titleStyle.alignment = TextAnchor.MiddleCenter;
//            GUILayout.Label($"Editing: {pattern.Name}", titleStyle);
//            GUILayout.Space(15);

//            EditorGUILayout.BeginHorizontal();
//            GUILayout.Label("Repeat Interval:", GUILayout.Width(100));
//            float newInterval = EditorGUILayout.Slider(pattern.RepeatInterval, 0.1f, 5.0f, GUILayout.Width(250));
//            GUILayout.Label($"{newInterval:F1}s", GUILayout.Width(40));

//            if (Mathf.Abs(newInterval - pattern.RepeatInterval) > 0.01f)
//            {
//                pattern.RepeatInterval = newInterval;
//                mainWindow.SaveCustomPatterns();
//            }
//            EditorGUILayout.EndHorizontal();

//            GUILayout.Space(25);
//            GUILayout.Label("Pattern Elements:", EditorStyles.boldLabel);
//            GUILayout.Space(10);

//            if (pattern.Elements.Count == 0)
//            {
//                EditorGUILayout.HelpBox("No elements in this pattern.", MessageType.Info);
//            }
//            else
//            {
//                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

//                for (int i = 0; i < pattern.Elements.Count; i++)
//                {
//                    var element = pattern.Elements[i];

//                    EditorGUILayout.BeginVertical("box", GUILayout.MinHeight(80));

//                    EditorGUILayout.BeginHorizontal();
//                    GUIStyle elementStyle = new GUIStyle(EditorStyles.boldLabel);
//                    elementStyle.fontSize = 12;
//                    GUILayout.Label($"{element.Name}", elementStyle, GUILayout.Width(150));
//                    GUILayout.Label($"({element.Pattern})", EditorStyles.miniLabel, GUILayout.Width(150));

//                    if (GUILayout.Button("Remove", GUILayout.Width(70), GUILayout.Height(22)))
//                    {
//                        pattern.Elements.RemoveAt(i);
//                        mainWindow.SaveCustomPatterns();
//                        return;
//                    }
//                    EditorGUILayout.EndHorizontal();

//                    GUILayout.Space(8);

//                    EditorGUILayout.BeginHorizontal();
//                    GUILayout.Label("Intensity:", GUILayout.Width(80));
//                    float newIntensity = EditorGUILayout.Slider(element.Intensity, 0f, 1f, GUILayout.Width(200));
//                    GUILayout.Label($"{(newIntensity * 100):F0}%", GUILayout.Width(40));

//                    if (Mathf.Abs(newIntensity - element.Intensity) > 0.01f)
//                    {
//                        element.Intensity = newIntensity;
//                        mainWindow.SaveCustomPatterns();
//                    }
//                    EditorGUILayout.EndHorizontal();

//                    EditorGUILayout.BeginHorizontal();
//                    GUILayout.Label("Duration:", GUILayout.Width(80));
//                    float newDuration = EditorGUILayout.Slider(element.Duration, 0.05f, 2.0f, GUILayout.Width(200));
//                    GUILayout.Label($"{newDuration:F2}s", GUILayout.Width(40));

//                    if (Mathf.Abs(newDuration - element.Duration) > 0.01f)
//                    {
//                        element.Duration = newDuration;
//                        mainWindow.SaveCustomPatterns();
//                    }
//                    EditorGUILayout.EndHorizontal();

//                    EditorGUILayout.EndVertical();
//                    GUILayout.Space(10);
//                }

//                EditorGUILayout.EndScrollView();
//            }

//            GUILayout.Space(25);

//            EditorGUILayout.BeginHorizontal();
//            GUILayout.FlexibleSpace();
//            if (GUILayout.Button("Test Pattern", GUILayout.Width(120), GUILayout.Height(30)))
//            {
//                mainWindow.PlayCustomPattern(pattern);
//            }

//            GUILayout.Space(20);

//            if (GUILayout.Button("Close", GUILayout.Width(100), GUILayout.Height(30)))
//            {
//                Close();
//            }
//            GUILayout.FlexibleSpace();
//            EditorGUILayout.EndHorizontal();
//        }
//    }
//}
//#endif
