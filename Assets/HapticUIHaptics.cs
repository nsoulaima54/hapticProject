using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Selectable))]
public class HapticUIHaptics : MonoBehaviour, IPointerClickHandler, IPointerDownHandler,
    IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [Header("Haptic Settings")]
    [Tooltip("If empty, will use gameObject name")]
    public string displayName = "";

    [Header("Event Settings")]
    public bool useClickEvents = true;
    public bool usePointerEvents = true;
    public bool useSelectEvents = true;

    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();

        // Set display name if empty
        if (string.IsNullOrEmpty(displayName))
            displayName = gameObject.name;

        // If it's a button, hook up events automatically
        Button button = GetComponent<Button>();
        if (button != null && useClickEvents)
        {
            button.onClick.AddListener(() =>
            {
                if (HapticRuntimeManager.Instance != null)
                {
                    HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIButtonClick);
                }
            });
        }
    }

    private void Start()
    {
        // If this is a Toggle, also hook up its events
        Toggle toggle = GetComponent<Toggle>();
        if (toggle != null && useClickEvents)
        {
            toggle.onValueChanged.AddListener((isOn) =>
            {
                if (HapticRuntimeManager.Instance != null)
                {
                    HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIButtonClick);
                }
            });
        }
    }

    // ========== POINTER EVENTS ==========
    public void OnPointerClick(PointerEventData eventData)
    {
        // This is already handled by Button.onClick for buttons
        // For non-button UI elements, we can handle it here
        if (useClickEvents && HapticRuntimeManager.Instance != null && GetComponent<Button>() == null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIButtonClick);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (usePointerEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIButtonDown);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (usePointerEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIButtonUp);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (usePointerEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIPointerEnter);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (usePointerEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIPointerExit);
        }
    }

    // ========== SELECTION EVENTS ==========
    public void OnSelect(BaseEventData eventData)
    {
        if (useSelectEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UISelect);
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (useSelectEvents && HapticRuntimeManager.Instance != null)
        {
            HapticRuntimeManager.Instance.OnInteractionEvent(gameObject, InteractionEventType.UIDeselect);
        }
    }
}