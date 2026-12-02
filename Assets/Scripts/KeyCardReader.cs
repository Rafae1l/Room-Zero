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

    [Header("Reader Audio")]
    [SerializeField] private AudioSource readerAudioSource;
    [SerializeField] private AudioClip accessGrantedClip;
    [SerializeField] private AudioClip accessDeniedClip;
    [SerializeField] private float deniedCooldown = 1.0f;

    [Header("Unlock Action")]
    public UnityEvent onAccessGranted;

    private bool isUnlocked = false;
    private float nextDeniedSoundTime = 0f;
    private Material lightMat;

    private void Start()
    {
        if (readerAudioSource == null)
            readerAudioSource = GetComponent<AudioSource>();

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

        Keycard card = other.GetComponentInParent<Keycard>();
        if (card == null) return;

        if (card.cardID == requiredCardID)
        {
            // Correct keycard!
            isUnlocked = true;
            SetLightColor(unlockedColor);

            if (readerAudioSource != null && accessGrantedClip != null)
                readerAudioSource.PlayOneShot(accessGrantedClip);

            onAccessGranted?.Invoke();
            Debug.Log($"Access granted for {requiredCardID}!");
        }
        else if (Time.time >= nextDeniedSoundTime)
        {
            // Wrong keycard!
            nextDeniedSoundTime = Time.time + deniedCooldown;

            if (readerAudioSource != null && accessDeniedClip != null)
                readerAudioSource.PlayOneShot(accessDeniedClip);

            Debug.Log($"Access denied! Expected {requiredCardID}, got {card.cardID}.");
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
