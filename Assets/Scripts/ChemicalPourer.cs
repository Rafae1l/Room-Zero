using UnityEngine;

public enum ChemicalColor { Red, Blue, Yellow }

public class ChemicalPourer : MonoBehaviour
{
    [Header("Chemical Settings")]
    public ChemicalColor chemicalType;
    [SerializeField] private Transform spoutPoint;
    [SerializeField] private ParticleSystem pourParticles;
    [SerializeField] private float pourAngleThreshold = 95f; // Pours as soon as tilted past horizontal
    [SerializeField] private float pourRange = 0.6f;
    [SerializeField] private float pourRadius = 0.05f; // Wider stream so it's easy to hit tubes in VR

    private void Update()
    {
        // 0 = upside down, 90 = sideways, 180 = upright
        bool isTilted = Vector3.Angle(transform.up, Vector3.down) < pourAngleThreshold;

        if (isTilted)
        {
            if (pourParticles != null && !pourParticles.isPlaying)
                pourParticles.Play();

            DetectVialBelow();
        }
        else
        {
            if (pourParticles != null && pourParticles.isPlaying)
                pourParticles.Stop();
        }
    }

    private void DetectVialBelow()
    {
        if (spoutPoint == null) return;

        Debug.DrawRay(spoutPoint.position, Vector3.down * pourRange, Color.green);

        // SphereCastAll gives a forgiving width and ignores the bottle's own collider
        RaycastHit[] hits = Physics.SphereCastAll(spoutPoint.position, pourRadius, Vector3.down, pourRange);
        foreach (RaycastHit hit in hits)
        {
            MixableVial vial = hit.collider.GetComponentInParent<MixableVial>();
            if (vial != null)
            {
                vial.AddReagent(chemicalType);
                break;
            }
        }
    }
}
