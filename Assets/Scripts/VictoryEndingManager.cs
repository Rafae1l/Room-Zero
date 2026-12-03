using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryEndingManager : MonoBehaviour
{
    [Header("Player & Void Room Teleport")]
    [Tooltip("Drag your root OVRCameraRig / Player object here")]
    [SerializeField] private Transform playerRig;
    [Tooltip("Drag VictorySpawnPoint inside VictoryVoidRoom here")]
    [SerializeField] private Transform victorySpawnPoint;
    [Tooltip("Drag locomotion scripts here (e.g., OVRPlayerController, Locomotor, PlayerFootsteps) to freeze movement")]
    [SerializeField] private Behaviour[] movementScriptsToDisable;

    [Header("Victory UI")]
    [SerializeField] private TMP_Text completionTimeText;

    [Header("Audio & Transition")]
    [SerializeField] private AudioSource victoryAudioSource;
    [SerializeField] private AudioClip victoryFanfareClip;
    [SerializeField] private float fadeDuration = 1.2f;

    private bool hasEscaped = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasEscaped) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<OVRCameraRig>() != null)
        {
            hasEscaped = true;
            StartCoroutine(TriggerVictorySequence());
        }
    }

    private IEnumerator TriggerVictorySequence()
    {
        if (victoryAudioSource != null && victoryFanfareClip != null)
            victoryAudioSource.PlayOneShot(victoryFanfareClip);

        // 1. Fade the headset screen to black
        OVRScreenFade screenFade = FindFirstObjectByType<OVRScreenFade>();
        if (screenFade != null)
            screenFade.FadeOut();

        yield return new WaitForSeconds(fadeDuration);

        // 2. Update the completion timer text
        float totalSeconds = Time.realtimeSinceStartup;
        int minutes = Mathf.FloorToInt(totalSeconds / 60f);
        int seconds = Mathf.FloorToInt(totalSeconds % 60f);

        if (completionTimeText != null)
            completionTimeText.text = $"Escape Time: {minutes:00}:{seconds:00}";

        // 3. Teleport the player rig into the Void Room and lock joystick/locomotion movement
        if (playerRig != null && victorySpawnPoint != null)
        {
            CharacterController cc = playerRig.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            foreach (Behaviour script in movementScriptsToDisable)
            {
                if (script != null) script.enabled = false;
            }

            playerRig.position = victorySpawnPoint.position;
            playerRig.rotation = victorySpawnPoint.rotation;
        }

        // 4. Fade back in inside the clean Void Room
        if (screenFade != null)
            screenFade.FadeIn();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
