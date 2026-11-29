using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

public class MixableVial : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FormulaChecklist formulaChecklist;
    [SerializeField] private GameObject liquidMesh;
    [SerializeField] private Renderer liquidRenderer;
    [SerializeField] private Color incompleteColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private SnapInteractor snapInteractor;

    private List<ChemicalColor> addedChemicals = new List<ChemicalColor>();
    private bool isComplete = false;
    private Color lockedCompletedColor;
    private Material liquidMatInstance;

    private void Awake()
    {
        if (liquidRenderer != null)
        {
            liquidMatInstance = liquidRenderer.material;
        }
    }

    private void Start()
    {
        // Auto-find the whiteboard checklist if you forget to drag it in
        if (formulaChecklist == null)
        {
            formulaChecklist = FindFirstObjectByType<FormulaChecklist>();
        }

        if (!isComplete)
        {
            if (liquidMesh != null) liquidMesh.SetActive(false);
            if (snapInteractor != null) snapInteractor.enabled = false;
        }
    }

    public void AddReagent(ChemicalColor chem)
    {
        if (isComplete || addedChemicals.Contains(chem)) return;

        addedChemicals.Add(chem);
        Debug.Log($"{gameObject.name} received {chem}");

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
        if (formulaChecklist != null &&
            formulaChecklist.TryCompleteAnyFormula(addedChemicals[0], addedChemicals[1], out Color matchedColor))
        {
            isComplete = true;
            lockedCompletedColor = matchedColor;
            SetLiquidColor(lockedCompletedColor);

            if (snapInteractor != null) snapInteractor.enabled = true;
            Debug.Log($"{gameObject.name} formula complete! Ready for specimen tank.");
        }
        else
        {
            Debug.Log($"{gameObject.name} invalid or duplicate mixture! Resetting...");
            ResetVial();
        }
    }

    private void OnTransformParentChanged()
    {
        if (isComplete)
        {
            if (liquidMesh != null) liquidMesh.SetActive(true);
            SetLiquidColor(lockedCompletedColor);
        }
    }

    public void ResetVial()
    {
        if (isComplete) return;

        addedChemicals.Clear();
        if (liquidMesh != null) liquidMesh.SetActive(false);
        if (snapInteractor != null) snapInteractor.enabled = false;
    }

    private void SetLiquidColor(Color col)
    {
        if (liquidMatInstance != null)
        {
            liquidMatInstance.SetColor("_BaseColor", col);
            liquidMatInstance.color = col;
        }
    }
}
