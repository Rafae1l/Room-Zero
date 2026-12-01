using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CircuitBreakerManager : MonoBehaviour
{
    [Header("Fuse Settings")]
    [SerializeField] private CircuitHintPaper hintPaper;

    public int fusesInserted = 0;
    public int requiredFuses = 3;
    [SerializeField] private Renderer fusePanelLight;
    [SerializeField] private Color noFusesColor = Color.red;
    [SerializeField] private Color fusesReadyColor = Color.yellow;
    [SerializeField] private Color powerRestoredColor = Color.green;

    [Header("Switch Sequence Settings")]
    [Tooltip("Enter the exact order of switch IDs (e.g., 3, 1, 5, 2, 4)")]
    [SerializeField] private List<int> correctSwitchSequence = new List<int> { 3, 1, 5, 2, 4 };
    [SerializeField] private List<BreakerSwitch> allSwitches = new List<BreakerSwitch>();

    [Header("Events")]
    public UnityEvent onAllFusesInserted;
    public UnityEvent onPowerRestored;

    private List<int> currentInputSequence = new List<int>();
    private bool fusesComplete = false;
    private bool puzzleSolved = false;
    private Material panelMat;

    private void Start()
    {
        if (fusePanelLight != null)
        {
            panelMat = fusePanelLight.material;
            panelMat.EnableKeyword("_EMISSION");
            SetPanelColor(noFusesColor);
        }
    }

    // Call this from each of the 3 Fuse Snap Zones (When Select)
    public void AddFuse()
    {
        if (fusesComplete) return;

        fusesInserted++;
        if (hintPaper != null){
            hintPaper.UpdateFuseProgress(fusesInserted, requiredFuses);
        }

        Debug.Log($"Fuse inserted! ({fusesInserted}/{requiredFuses})");

        if (fusesInserted >= requiredFuses)
        {
            fusesComplete = true;
            SetPanelColor(fusesReadyColor);
            onAllFusesInserted?.Invoke();
            Debug.Log("All 3 fuses installed! Breaker switches are now active.");
        }
    }

    // Called automatically by each BreakerSwitch when flipped ON
    public void RegisterSwitchFlip(int switchID)
    {
        if (puzzleSolved) return;

        // Ignore or reset if player flips switches before inserting all 3 fuses
        if (!fusesComplete)
        {
            Debug.Log("Breaker box has no fuses! Insert all 3 fuses first.");
            ResetAllSwitches();
            return;
        }

        currentInputSequence.Add(switchID);
        int stepIndex = currentInputSequence.Count - 1;

        // Check if the switch flipped matches the expected switch at this step
        if (currentInputSequence[stepIndex] != correctSwitchSequence[stepIndex])
        {
            Debug.Log($"Wrong switch order! Expected {correctSwitchSequence[stepIndex]}, got {switchID}. Resetting switches...");
            ResetAllSwitches();
            return;
        }

        // Check if all 5 switches were flipped in the exact right order
        if (currentInputSequence.Count >= correctSwitchSequence.Count)
        {
            puzzleSolved = true;
            if (hintPaper != null){
                hintPaper.CompleteSwitchTask();
            }

            SetPanelColor(powerRestoredColor);
            onPowerRestored?.Invoke();
            Debug.Log("Circuit sequence complete! Power restored to Specimen Tank!");
        }
    }

        // Called automatically when a BreakerSwitch is flipped back OFF
    public void UnregisterSwitchFlip(int switchID)
    {
        if (currentInputSequence.Contains(switchID))
        {
            currentInputSequence.Remove(switchID);
            Debug.Log($"Switch {switchID} removed from sequence. Current count: {currentInputSequence.Count}");
        }
    }


    private void ResetAllSwitches()
    {
        currentInputSequence.Clear();
        foreach (BreakerSwitch sw in allSwitches)
        {
            if (sw != null) sw.ResetSwitch();
        }
    }

    private void SetPanelColor(Color col)
    {
        if (panelMat != null)
        {
            panelMat.SetColor("_BaseColor", col);
            panelMat.color = col;
            panelMat.SetColor("_EmissionColor", col * 2f);
        }
    }
}
