using UnityEngine;
using Oculus.Interaction;

public class DrawerItem : MonoBehaviour
{
    [Tooltip("Drag the sliding drawer object here")]
    [SerializeField] private Transform drawerTransform;

    private Rigidbody rb;
    private Grabbable grabbable;
    private bool isInsideDrawer = true;
    private Vector3 lastDrawerPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<Grabbable>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void Start()
    {
        if (drawerTransform != null)
            lastDrawerPos = drawerTransform.position;
    }

    private void LateUpdate()
    {
        // Move cleanly with the drawer without inheriting its distorted scale
        if (isInsideDrawer && drawerTransform != null)
        {
            Vector3 drawerDelta = drawerTransform.position - lastDrawerPos;
            transform.position += drawerDelta;
            lastDrawerPos = drawerTransform.position;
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
        if (evt.Type == PointerEventType.Select && isInsideDrawer)
        {
            isInsideDrawer = false;
        }

        if (evt.Type == PointerEventType.Unselect && !isInsideDrawer)
        {
            Invoke(nameof(EnablePhysics), 0.05f);
        }
    }

    private void EnablePhysics()
    {
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}
