using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(AudioSource))]
public class GrabbableObjectAudio : MonoBehaviour
{
    [Header("Grab & Drop Sounds")]
    [SerializeField] private AudioClip grabClip;
    [SerializeField] private AudioClip dropImpactClip;
    [SerializeField] private float minImpactVelocity = 1.5f;
    [SerializeField] private float impactCooldown = 0.4f;

    [Header("Liquid Sloshing (For Bottles & Test Tubes)")]
    [SerializeField] private bool enableLiquidSlosh = false;
    [SerializeField] private AudioClip liquidSloshClip;
    [SerializeField] private float sloshShakeSpeed = 1.2f;
    [SerializeField] private float sloshCooldown = 0.45f;

    private AudioSource audioSource;
    private Grabbable grabbable;
    private Rigidbody rb;
    private SnapInteractor snapInteractor;
    private Vector3 lastPos;
    private float nextSloshTime = 0f;
    private float nextImpactTime = 1.5f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;

        grabbable = GetComponent<Grabbable>();
        rb = GetComponent<Rigidbody>();
        snapInteractor = GetComponentInChildren<SnapInteractor>();
        lastPos = transform.position;
    }

    private void OnEnable()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised += OnPointerEvent;
    }

    private void OnDisable()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised -= OnPointerEvent;
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select && grabClip != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(grabClip);
        }
    }

    private void Update()
    {
        if (!enableLiquidSlosh || liquidSloshClip == null) return;

        float speed = (transform.position - lastPos).magnitude / Time.deltaTime;
        lastPos = transform.position;

        if (speed >= sloshShakeSpeed && Time.time >= nextSloshTime)
        {
            nextSloshTime = Time.time + sloshCooldown;
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(liquidSloshClip, 0.6f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (dropImpactClip == null || Time.time < nextImpactTime) return;
        if (rb != null && rb.isKinematic) return;

        // Never play drop sounds when snapped into a socket!
        if (snapInteractor != null && snapInteractor.State == InteractorState.Select) return;

        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed >= minImpactVelocity)
        {
            nextImpactTime = Time.time + impactCooldown;
            float vol = Mathf.Clamp01(impactSpeed / 5f);
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(dropImpactClip, vol);
        }
    }
}
