using UnityEngine;

public class KeycardReaderManager : MonoBehaviour
{
    [Header("Keycard")]
    public GameObject exitKeycard;

    [Header("Indicator")]
    public Renderer keycardIndicator;
    public Color lockedColor = Color.red;
    public Color unlockedColor = Color.green;

    [Header("Exit Door")]
    public Transform exitDoor;
    public Vector3 slideOffset = new Vector3(1.2f, 0f, 0f);
    public float slideSpeed = 2.0f;

    [Header("Misty Portal")]
    public GameObject mistyPortal;

    [Header("Door Audio")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioClip doorSlideClip1;
    [SerializeField] private AudioClip doorSlideClip2;

    private bool unlocked = false;
    private bool doorIsOpening = false;
    private Vector3 closedPosition;
    private Vector3 openPosition;

    private void Start()
    {
        if (exitDoor != null)
        {
            closedPosition = exitDoor.localPosition;
            openPosition = closedPosition + slideOffset;
        }

        // Keep the misty portal hidden until the door finishes opening
        if (mistyPortal != null)
        {
            mistyPortal.SetActive(false);
        }

        unlocked = false;
        UpdateIndicator(lockedColor);
    }

    private void Update()
    {
        if (!doorIsOpening || exitDoor == null)
            return;

        exitDoor.localPosition = Vector3.MoveTowards(
            exitDoor.localPosition,
            openPosition,
            slideSpeed * Time.deltaTime
        );

        // Once the door reaches the open position, ignite the misty portal!
        if (Vector3.Distance(exitDoor.localPosition, openPosition) < 0.001f)
        {
            exitDoor.localPosition = openPosition;
            doorIsOpening = false;

            if (mistyPortal != null)
            {
                mistyPortal.SetActive(true);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (unlocked || exitKeycard == null)
            return;

        if (other.gameObject == exitKeycard ||
            other.transform.IsChildOf(exitKeycard.transform))
        {
            UnlockDoor();
        }
    }

    private void UnlockDoor()
    {
        unlocked = true;
        UpdateIndicator(unlockedColor);

        if (exitDoor != null)
        {
            doorIsOpening = true;

            if (doorAudioSource != null)
            {
                if (doorSlideClip1 != null)
                    doorAudioSource.PlayOneShot(doorSlideClip1);

                if (doorSlideClip2 != null)
                    doorAudioSource.PlayOneShot(doorSlideClip2);
            }
        }

        Debug.Log("Keycard accepted! Exit door sliding open.");
    }

    private void UpdateIndicator(Color color)
    {
        if (keycardIndicator != null)
        {
            keycardIndicator.material.color = color;
        }
    }
}
