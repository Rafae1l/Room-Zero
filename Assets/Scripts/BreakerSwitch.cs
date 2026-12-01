using UnityEngine;

public class BreakerSwitch : MonoBehaviour
{
    [Header("Switch Settings")]
    public int switchID = 1;
    [SerializeField] private CircuitBreakerManager breakerManager;

    [Header("Trigger Sensitivity")]
    [Tooltip("Degrees pulled down to turn ON")]
    [SerializeField] private float pullDegreesToTurnOn = 35f;
    [Tooltip("Degrees pushed back up to turn OFF (keep lower than TurnOn to avoid flickering)")]
    [SerializeField] private float releaseDegreesToTurnOff = 20f;

    [Header("Switch Indicator LED")]
    [SerializeField] private Renderer ledRenderer;
    [SerializeField] private Color offColor = Color.red;
    [SerializeField] private Color onColor = Color.green;

    private bool isOn = false;
    private Material ledMat;
    private Quaternion offRotation;

    private void Awake()
    {
        offRotation = transform.localRotation;
    }

    private void Start()
    {
        if (ledRenderer != null)
        {
            ledMat = ledRenderer.material;
            ledMat.EnableKeyword("_EMISSION");
        }
        ResetSwitch();
    }

    private void Update()
    {
        float anglePulled = Quaternion.Angle(offRotation, transform.localRotation);

        if (!isOn && anglePulled >= pullDegreesToTurnOn)
        {
            TurnOn();
        }
        else if (isOn && anglePulled <= releaseDegreesToTurnOff)
        {
            TurnOff();
        }
    }

    private void TurnOn()
    {
        isOn = true;
        SetLED(onColor);
        Debug.Log($"Switch {switchID} turned ON!");

        if (breakerManager != null)
            breakerManager.RegisterSwitchFlip(switchID);
    }

    private void TurnOff()
    {
        isOn = false;
        SetLED(offColor);
        Debug.Log($"Switch {switchID} turned OFF!");

        if (breakerManager != null)
            breakerManager.UnregisterSwitchFlip(switchID);
    }

    public void ResetSwitch()
    {
        isOn = false;
        transform.localRotation = offRotation;
        SetLED(offColor);
    }

    private void SetLED(Color col)
    {
        if (ledMat != null)
        {
            ledMat.SetColor("_BaseColor", col);
            ledMat.color = col;
            ledMat.SetColor("_EmissionColor", col * 2f);
        }
    }
}
