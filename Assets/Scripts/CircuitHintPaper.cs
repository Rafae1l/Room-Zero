using UnityEngine;
using TMPro;

public class CircuitHintPaper : MonoBehaviour
{
    [Header("Paper Text Lines")]
    [SerializeField] private TextMeshProUGUI fuseTaskText;
    [SerializeField] private TextMeshProUGUI switchHintText;

    [Header("Formatting")]
    [SerializeField] private string fuseTaskPrefix = "[ ] Find and insert all 6 fuses";
    [SerializeField] private Color completedColor = new Color(0.15f, 0.55f, 0.15f, 1f);

    [Header("Audio")]
    [SerializeField] private AudioSource boardAudioSource;
    [SerializeField] private AudioClip objectiveCompleteClip;


    private void Start()
    {
        UpdateFuseProgress(0, 6);
    }

    // Call this whenever a fuse is inserted
    public void UpdateFuseProgress(int currentFuses, int totalFuses)
    {
        if (fuseTaskText == null) return;

        if (currentFuses < totalFuses)
        {
            fuseTaskText.text = $"{fuseTaskPrefix} ({currentFuses}/{totalFuses})";
        }
        else
        {
            string completedLine = fuseTaskPrefix.Replace("[ ]", "[X]");
            fuseTaskText.text = $"{completedLine} ({totalFuses}/{totalFuses})";
            fuseTaskText.fontStyle |= FontStyles.Strikethrough;
            fuseTaskText.color = completedColor;
            fuseTaskText.ForceMeshUpdate();
        }
    }

    // Call this when the 5-switch sequence is solved
    public void CompleteSwitchTask()
    {
        if (switchHintText == null) return;

        switchHintText.text = switchHintText.text.Replace("[ ]", "[X]");
        switchHintText.fontStyle |= FontStyles.Strikethrough;
        switchHintText.color = completedColor;
        switchHintText.ForceMeshUpdate();
        if (boardAudioSource != null && objectiveCompleteClip != null)    boardAudioSource.PlayOneShot(objectiveCompleteClip);

    }
}
