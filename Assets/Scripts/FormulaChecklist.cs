using UnityEngine;
using TMPro;

public class FormulaChecklist : MonoBehaviour
{
    [Header("Checklist Text Lines")]
    [SerializeField] private TextMeshProUGUI formula1Text; // Red + Blue
    [SerializeField] private TextMeshProUGUI formula2Text; // Blue + Yellow
    [SerializeField] private TextMeshProUGUI formula3Text; // Red + Yellow

    [SerializeField] private MainObjectiveBoard mainBoard;

    [Header("Audio")]
    [SerializeField] private AudioSource boardAudioSource;
    [SerializeField] private AudioClip objectiveCompleteClip;


    [Header("Result Colors for Each Formula")]
    [SerializeField] private Color formula1Color = new Color(0.6f, 0.1f, 0.9f, 1f); // Purple
    [SerializeField] private Color formula2Color = new Color(0.1f, 0.8f, 0.2f, 1f); // Green
    [SerializeField] private Color formula3Color = new Color(1.0f, 0.5f, 0.0f, 1f); // Orange

    [Header("Completed Styling")]
    [SerializeField] private Color completedTextColor = new Color(0.15f, 0.55f, 0.15f, 1f);

    private bool formula1Done = false;
    private bool formula2Done = false;
    private bool formula3Done = false;

    // Called by ANY test tube when 2 chemicals have been poured into it
    public bool TryCompleteAnyFormula(ChemicalColor chemA, ChemicalColor chemB, out Color resultColor)
    {
        // Formula 1: Red + Blue
        if (!formula1Done && HasPair(chemA, chemB, ChemicalColor.Red, ChemicalColor.Blue))
        {
            formula1Done = true;
            resultColor = formula1Color;
            MarkLineComplete(formula1Text, "Formula 1");
            return true;
        }

        // Formula 2: Blue + Yellow
        if (!formula2Done && HasPair(chemA, chemB, ChemicalColor.Blue, ChemicalColor.Yellow))
        {
            formula2Done = true;
            resultColor = formula2Color;
            MarkLineComplete(formula2Text, "Formula 2");
            return true;
        }

        // Formula 3: Red + Yellow
        if (!formula3Done && HasPair(chemA, chemB, ChemicalColor.Red, ChemicalColor.Yellow))
        {
            formula3Done = true;
            resultColor = formula3Color;
            MarkLineComplete(formula3Text, "Formula 3");
            return true;
        }

        // Either an invalid combination OR that formula was already made in another tube!
        resultColor = Color.white;
        return false;
    }

    private bool HasPair(ChemicalColor a, ChemicalColor b, ChemicalColor target1, ChemicalColor target2)
    {
        return (a == target1 && b == target2) || (a == target2 && b == target1);
    }

    private void MarkLineComplete(TextMeshProUGUI line, string label)
    {
        if (line == null) return;

        line.text = line.text.Replace("[ ]", "[X]");
        line.fontStyle |= FontStyles.Strikethrough;
        line.color = completedTextColor;
        line.ForceMeshUpdate();
        if (boardAudioSource != null && objectiveCompleteClip != null) boardAudioSource.PlayOneShot(objectiveCompleteClip);

        Debug.Log($"Whiteboard updated: {label} crossed off!");

        if (mainBoard != null) mainBoard.RegisterChemicalCreated();
    }
}
