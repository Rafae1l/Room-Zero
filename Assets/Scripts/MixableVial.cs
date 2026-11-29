using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction; // Meta XR Interaction SDK namespace

public class MixableVial : MonoBehaviour
{
    [Header("Recipe Setup")]
    [Tooltip("The 2 base chemicals needed to complete this specific vial")]
    public ChemicalColor requiredChem1;
    public ChemicalColor requiredChem2;

    [Header("Visuals & Snap")]
    [SerializeField] private GameObject liquidMesh;
    [SerializeField] private Renderer liquidRenderer;
    [SerializeField] private Color incompleteColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);
    [SerializeField] private Color completedColor = Color.magenta;
    [SerializeField] private SnapInteractor snapInteractor;

    private HashSet<ChemicalColor> addedChemicals = new HashSet<ChemicalColor>();
    private bool isComplete = false;

    private void Start()
    {
        // Hide liquid and disable snapping to the Specimen Tank until mixed
        if (liquidMesh != null) liquidMesh.SetActive(false);
        if (snapInteractor != null) snapInteractor.enabled = false;
    }

    public void AddReagent(ChemicalColor chem)
    {
        if (isComplete || addedChemicals.Contains(chem)) return;

        addedChemicals.Add(chem);
        Debug.Log($"{gameObject.name} received {chem}");

        // Show liquid after first pour
        if (liquidMesh != null && !liquidMesh.activeSelf)
            liquidMesh.SetActive(true);

        if (addedChemicals.Count == 1)
        {
            SetLiquidColor(incompleteColor);
        }
        else if (addedChemicals.Count >= 2)
        {
            CheckRecipe();
        }
    }

    private void CheckRecipe()
    {
        if (addedChemicals.Contains(requiredChem1) && addedChemicals.Contains(requiredChem2))
        {
            isComplete = true;
            SetLiquidColor(completedColor);

            // Unlock snapping so this vial can now be inserted into the Specimen Tank!
            if (snapInteractor != null) snapInteractor.enabled = true;
            Debug.Log($"{gameObject.name} formula complete! Ready for specimen tank.");
        }
        else
        {
            // Wrong mix! Reset the vial so the player can try again
            Debug.Log($"{gameObject.name} wrong mixture! Resetting...");
            ResetVial();
        }
    }

    public void ResetVial()
    {
        addedChemicals.Clear();
        isComplete = false;
        if (liquidMesh != null) liquidMesh.SetActive(false);
        if (snapInteractor != null) snapInteractor.enabled = false;
    }

    private void SetLiquidColor(Color col)
    {
        if (liquidRenderer != null)
            liquidRenderer.material.color = col;
    }
}
