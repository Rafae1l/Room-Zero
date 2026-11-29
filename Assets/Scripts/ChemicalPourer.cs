using UnityEngine;

public enum ChemicalColor { Red, Blue, Yellow }

public class ChemicalPourer : MonoBehaviour
{
    [Header("Chemical Settings")]
    public ChemicalColor chemicalType;
    [SerializeField] private Transform spoutPoint;
    [SerializeField] private ParticleSystem pourParticles;
    [SerializeField] private float pourAngleThreshold = 60f;
    [SerializeField] private float pourRange = 0.5f;

    private void Update()
    {
        // Check if the bottle is tilted downward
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

        // Cast a ray straight down from the bottle's spout
        if (Physics.Raycast(spoutPoint.position, Vector3.down, out RaycastHit hit, pourRange))
        {
            MixableVial vial = hit.collider.GetComponentInParent<MixableVial>();
            if (vial != null)
            {
                vial.AddReagent(chemicalType);
            }
        }
    }
}
