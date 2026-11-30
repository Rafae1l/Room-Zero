using UnityEngine;
using Oculus.Interaction;

public class DrawerItem : MonoBehaviour
{
    private Rigidbody rb;
    private Grabbable grabbable;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<Grabbable>();

        // Lock physics so it rides smoothly inside the drawer without falling through
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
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
        // The moment the player grabs the keycard, restore normal physics!
        if (evt.Type == PointerEventType.Select && rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}
