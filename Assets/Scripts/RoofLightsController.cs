using System.Collections.Generic;
using UnityEngine;

public class RoofLightsController : MonoBehaviour
{
    [Header("Unity Light Sources (Point / Spot Lights)")]
    [SerializeField] private List<Light> unityLights = new List<Light>();

    [Header("Glowing Light Fixture Meshes")]
    [SerializeField] private List<Renderer> lightFixtureRenderers = new List<Renderer>();
    [SerializeField] private Color unpoweredColor = new Color(0.15f, 0.15f, 0.15f, 1f);
    [SerializeField] private Color poweredColor = Color.white;
    [SerializeField] private float emissionIntensity = 2.5f;

    private List<Material> fixtureMaterials = new List<Material>();

    private void Start()
    {
        // Cache material instances for all ceiling light panels/bulbs
        foreach (Renderer rend in lightFixtureRenderers)
        {
            if (rend != null)
            {
                Material mat = rend.material;
                mat.EnableKeyword("_EMISSION");
                fixtureMaterials.Add(mat);
            }
        }

        // Start with all roof lights OFF
        SetLightsState(false);
    }

    // Call this from SpecimenController.OnPowerRestored()!
    public void TurnOnRoofLights()
    {
        SetLightsState(true);
        Debug.Log("Roof lights powered ON!");
    }

    private void SetLightsState(bool isOn)
    {
        // 1. Toggle actual Unity Light components
        foreach (Light l in unityLights)
        {
            if (l != null) l.enabled = isOn;
        }

        // 2. Toggle glowing emission on the ceiling light meshes
        Color targetColor = isOn ? poweredColor : unpoweredColor;
        Color targetEmission = isOn ? (poweredColor * emissionIntensity) : Color.black;

        foreach (Material mat in fixtureMaterials)
        {
            mat.SetColor("_BaseColor", targetColor);
            mat.color = targetColor;
            mat.SetColor("_EmissionColor", targetEmission);
        }
    }
}
