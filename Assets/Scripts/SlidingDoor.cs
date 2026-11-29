using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [Tooltip("Direction and distance to slide (e.g., X = 1.2 slides 1.2 meters to the side)")]
    [SerializeField] private Vector3 openOffset = new Vector3(1.2f, 0f, 0f);
    [SerializeField] private float slideSpeed = 2f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen = false;

    private void Start()
    {
        closedPos = transform.localPosition;
        openPos = closedPos + openOffset;
    }

    private void Update()
    {
        Vector3 target = isOpen ? openPos : closedPos;
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * slideSpeed);
    }

    public void OpenDoor()
    {
        isOpen = true;
    }
}
