using UnityEngine;

public class BreakerSwitch : MonoBehaviour
{
    [Header("Switch Settings")]
    [Tooltip("Unique ID for this switch (1, 2, 3, 4, or 5)")]
    public int switchID = 1;
    [SerializeField] private CircuitBreakerManager breakerManager;

    [Header("Rotation Angles (Local X)")]
    [SerializeField] private float offAngle = -45f;
    [SerializeField] private float onAngle = 45f;
    [SerializeField] private float triggerThreshold = 20f;

    [Header("Switch Indicator LED")]
    [SerializeField] private Renderer ledRenderer;
    [SerializeField] private Color offColor = Color.red;
    [SerializeField] private Color onColor = Color.green;

    private bool isOn = false;
    private Material ledMat;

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
        if (isOn) return;

        // Read current local X rotation (normalized to -180..180)
        float currentX = transform.localEulerAngles.x;
        if (currentX > 180f) currentX -= 360f;

        // Check if the player rotated the lever past the ON threshold
        if (currentX >= triggerThreshold)
        {
            TurnOn();
        }
    }

    private void TurnOn()
    {
        isOn = true;
        transform.localEulerAngles = new Vector3(onAngle, 0f, 0f);
        SetLED(onColor);

        if (breakerManager != null)
            breakerManager.RegisterSwitchFlip(switchID);
    }

    public void ResetSwitch()
    {
        isOn = false;
        transform.localEulerAngles = new Vector3(offAngle, 0f, 0f);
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
