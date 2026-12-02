using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag CenterEyeAnchor (your VR headset camera) here")]
    [SerializeField] private Transform headTransform;

    [Header("Footstep Clips & Timing")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float stepDistance = 0.65f;
    [SerializeField] private float volume = 0.4f;

    private AudioSource audioSource;
    private Vector3 lastFlatPos;
    private float distanceAccumulated = 0f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void Start()
    {
        if (headTransform == null && Camera.main != null)
            headTransform = Camera.main.transform;

        if (headTransform != null)
            lastFlatPos = GetFlatPosition(headTransform.position);
    }

    private void Update()
    {
        if (headTransform == null || footstepClips == null || footstepClips.Length == 0) return;

        Vector3 currentFlatPos = GetFlatPosition(headTransform.position);
        float moved = Vector3.Distance(currentFlatPos, lastFlatPos);

        if (moved > 0.001f && moved < 2.0f)
        {
            distanceAccumulated += moved;
            if (distanceAccumulated >= stepDistance)
            {
                distanceAccumulated = 0f;
                PlayRandomFootstep();
            }
        }

        lastFlatPos = currentFlatPos;
    }

    private Vector3 GetFlatPosition(Vector3 pos) => new Vector3(pos.x, 0f, pos.z);

    private void PlayRandomFootstep()
    {
        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        audioSource.pitch = Random.Range(0.92f, 1.08f);
        audioSource.PlayOneShot(clip, volume);
    }
}
