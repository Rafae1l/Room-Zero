using UnityEngine;
using UnityEngine.Events;

public class KeycardReader : MonoBehaviour
{
    [Header("Access Settings")]
    [SerializeField] private string requiredCardID = "CircuitRoom";

    [Header("Reader Indicator Light")]
    [SerializeField] private Renderer statusLightRenderer;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    [Header("Unlock Action")]
    public UnityEvent onAccessGranted;

    private bool isUnlocked = false;
    private Material lightMat;

    private void Start()
    {
        if (statusLightRenderer != null)
        {
            lightMat = statusLightRenderer.material;
            lightMat.EnableKeyword("_EMISSION");
            SetLightColor(lockedColor);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isUnlocked) return;

        // Check if the object touching the reader is the matching keycard
        Keycard card = other.GetComponentInParent<Keycard>();
        if (card != null && card.cardID == requiredCardID)
        {
            isUnlocked = true;
            SetLightColor(unlockedColor);
            onAccessGranted?.Invoke();
            Debug.Log($"Access granted for {requiredCardID}!");
        }
    }

    private void SetLightColor(Color col)
    {
        if (lightMat != null)
        {
            lightMat.SetColor("_BaseColor", col);
            lightMat.color = col;
            lightMat.SetColor("_EmissionColor", col * 2f);
        }
    }
}
