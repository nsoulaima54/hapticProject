using UnityEngine;
using UnityEngine.UI;

public class XR_PannelManager : MonoBehaviour
{
    #region Don't touch this! But try to understand this.
    public static XR_PannelManager _Instance;
    private OVRManager _ovrManager;
    public GameObject MainPannel;
    public Transform lookAtTarget; // VR_Eyecenter

    [Header("UI Einstellungen")]
    public GameObject SettingsPannel;

    public Vector3 rotationOffset = new Vector3(0, 180, 0);
    public float moveSpeed = 2f;
    public float rotationSpeed = 2f;
    public float startDelay = 0f;
    [SerializeField]
    private GameObject _Anchor; // When Switching between VR and Passtrhoguh the Main Pannel will be Set to this Gameobject Position
    [SerializeField]
    private GameObject _settingsPannelAnchor;
    [SerializeField]
    bool _passthroughEnabled;

    [Header("UI Buttons")]
    [SerializeField]
    private Button passthroughButton;

    private GameObject rigXR;
    private Vector3 lastKnownRigPos;
    [SerializeField]
    private GameObject virtualWorld;
    private GameObject locomotionRelevant;
    private GameObject microGesturesLocomotionHandInteractorGroupLeft;
    private GameObject microGesturesLocomotionHandInteractorGroupRight;

    [Header("UI Sprites")]
    [SerializeField]
    private Sprite passthroughActiveSprite;
    [SerializeField]
    private Sprite passthroughInactiveSprite;
    #endregion

    // You can add Code under this line

    [SerializeField] private GameObject startPage;
    [SerializeField] private GameObject secondPage;

    private void Awake()
    {
        #region Don't touch this!
        if (_Instance == null) _Instance = this;

        if (_ovrManager == null) _ovrManager = FindFirstObjectByType<OVRManager>();

        rigXR = _ovrManager.gameObject;
        locomotionRelevant = GameObject.FindGameObjectWithTag("BAKE");

        microGesturesLocomotionHandInteractorGroupLeft = GameObject.FindGameObjectWithTag("MicroLeft");
        microGesturesLocomotionHandInteractorGroupRight = GameObject.FindGameObjectWithTag("MicroRight");

        Camera cam = lookAtTarget.gameObject.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // Schwarz, Alpha 0
        #endregion

        // You can add Code under this line
        startPage.SetActive(true);
        secondPage.SetActive(false);
    }

    private void Update()
    {
        #region Don't touch this!
        // Blickrichtung berechnen zum lookAtTarget
        Vector3 direction = lookAtTarget.position - MainPannel.transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        // Offset-Rotation aus dem Inspector
        Quaternion offsetRotation = Quaternion.Euler(rotationOffset);
        Quaternion targetRotation = lookRotation * offsetRotation;
        // Weiche Rotation: Lerp zur Zielrotation
        MainPannel.transform.rotation = Quaternion.Lerp(MainPannel.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        Vector3 directionS = lookAtTarget.position - SettingsPannel.transform.position;
        Quaternion lookRotationS = Quaternion.LookRotation(directionS);
        // Offset-Rotation aus dem Inspector
        Quaternion offsetRotationS = Quaternion.Euler(rotationOffset);
        Quaternion targetRotationS = lookRotationS * offsetRotationS;
        SettingsPannel.transform.rotation = Quaternion.Lerp(SettingsPannel.transform.rotation, targetRotationS, rotationSpeed * Time.deltaTime);
        #endregion
    
        // You can add Code under this line.
    


    }

    void Start()
    {
        #region Don't touch this!
        _passthroughEnabled = false;
        foreach (Transform child in locomotionRelevant.transform)
        {
            child.gameObject.SetActive(true);
        }
        #endregion

        // You can add Code under this line.



    }

    public void Button_1_Function()
    {
        if (startPage.activeSelf)
        {
            startPage.SetActive(false);
            secondPage.SetActive(true);

        }else if (secondPage.activeSelf)
        {
            startPage.SetActive(true);
            secondPage.SetActive(false);
        }
    }

    public void Button_2_Function()
    {
        Debug.Log("I'm a text, which will be shown in the Console when you call this Function");
    }

    public void Button_3_Function()
    {
        // Insert your Code here
        Debug.Log("Hello World");
    }

    #region Don't touch this :) 
    public void CallSettingsPannel()
    {
        if (SettingsPannel.activeSelf)
        {
            SettingsPannel.SetActive(false);
        }
        else
        {
            SettingsPannel.SetActive(true);
            SettingsPannel.transform.position = _settingsPannelAnchor.transform.position;
            SettingsPannel.transform.rotation = _settingsPannelAnchor.transform.rotation;
        }
    }

    // Handle Passthrough
    public void PassthroughStatus()
    {
        _passthroughEnabled = !_passthroughEnabled;

        if (_passthroughEnabled)
        {
            if (_ovrManager != null)
            {
                _ovrManager.isInsightPassthroughEnabled = true;
                virtualWorld.SetActive(false);
                locomotionRelevant.SetActive(false);
                microGesturesLocomotionHandInteractorGroupLeft.SetActive(false);
                microGesturesLocomotionHandInteractorGroupRight.SetActive(false);
                lastKnownRigPos = rigXR.transform.position;
                rigXR.transform.position = new Vector3(0, 0, 0);

            }
            passthroughButton.GetComponent<Image>().sprite = passthroughActiveSprite;
        }
        else
        {
            if (_ovrManager != null)
            {
                _ovrManager.isInsightPassthroughEnabled = false;
                virtualWorld.SetActive(true);
                locomotionRelevant.SetActive(true);
                microGesturesLocomotionHandInteractorGroupLeft.SetActive(true);
                microGesturesLocomotionHandInteractorGroupRight.SetActive(true);
                rigXR.transform.position = lastKnownRigPos;
            }
            passthroughButton.GetComponent<Image>().sprite = passthroughInactiveSprite;
        }
        MainPannel.transform.position = _Anchor.transform.position;
    }

    public void ActivatePassthrough()
    {
        _passthroughEnabled = true;
        if (_ovrManager != null)
        {
            _ovrManager.isInsightPassthroughEnabled = true;
            virtualWorld.SetActive(false);
            locomotionRelevant.SetActive(false);
            microGesturesLocomotionHandInteractorGroupLeft.SetActive(false);
            microGesturesLocomotionHandInteractorGroupRight.SetActive(false);
            lastKnownRigPos = rigXR.transform.position;
            rigXR.transform.position = new Vector3(0, 0, 0);

        }
        passthroughButton.GetComponent<Image>().sprite = passthroughActiveSprite;
        MainPannel.transform.position = _Anchor.transform.position;
    }
#endregion
}
