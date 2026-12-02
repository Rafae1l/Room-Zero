using UnityEngine;
using TMPro;

public class MainObjectiveBoard : MonoBehaviour
{
    [Header("Main Objective Text Lines")]
    [SerializeField] private TextMeshProUGUI objective1Text; // Use Circuit Room keycard to enter
    [SerializeField] private TextMeshProUGUI objective2Text; // Restore power to the specimen
    [SerializeField] private TextMeshProUGUI objective3Text; // Find and use the Chemical Room keycard
    [SerializeField] private TextMeshProUGUI objective4Text; // Create chemical stabilizations (0/3)
    [SerializeField] private TextMeshProUGUI objective5Text; // Stabilize the specimen

    [Header("Audio")]
    [SerializeField] private AudioSource boardAudioSource;
    [SerializeField] private AudioClip objectiveCompleteClip;


    [Header("Completed Styling")]
    [SerializeField] private Color completedColor = new Color(0.15f, 0.55f, 0.15f, 1f);

    private int chemicalsCreated = 0;

    public void CompleteObjective1() => MarkComplete(objective1Text, "Objective 1: Circuit Room Accessed");
    public void CompleteObjective2() => MarkComplete(objective2Text, "Objective 2: Specimen Power Restored");
    public void CompleteObjective3() => MarkComplete(objective3Text, "Objective 3: Chemical Room Accessed");
    public void CompleteObjective5() => MarkComplete(objective5Text, "Objective 5: Specimen Stabilized");

    // Called each time one of the 3 formulas is mixed in the Chemical Room
    public void RegisterChemicalCreated()
    {
        chemicalsCreated++;
        if (objective4Text != null && chemicalsCreated < 3)
        {
            objective4Text.text = $"[ ] Create chemical stabilizations ({chemicalsCreated}/3)";
        }
        else if (chemicalsCreated >= 3)
        {
            if (objective4Text != null)
                objective4Text.text = "[ ] Create chemical stabilizations (3/3)";
            MarkComplete(objective4Text, "Objective 4: All 3 Chemicals Created");
        }
    }

    private void MarkComplete(TextMeshProUGUI line, string logLabel)
    {
        if (line == null) return;

        line.text = line.text.Replace("[ ]", "[X]");
        line.fontStyle |= FontStyles.Strikethrough;
        line.color = completedColor;
        line.ForceMeshUpdate();
        if (boardAudioSource != null && objectiveCompleteClip != null) boardAudioSource.PlayOneShot(objectiveCompleteClip);

        Debug.Log($"Main Board updated: {logLabel}");
    }
}
