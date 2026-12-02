using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [Header("Target Scene")]
    [Tooltip("Exact name of the next scene in Build Settings")]
    [SerializeField] private string nextSceneName = "Scene2";

    [Header("Transition Timing")]
    [SerializeField] private float fadeDuration = 1.0f;

    private bool isTransitioning = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTransitioning) return;

        // Trigger when the player's Camera Rig / Head enters the doorway
        if (other.CompareTag("Player") || other.GetComponentInParent<OVRCameraRig>() != null)
        {
            isTransitioning = true;
            StartCoroutine(TransitionToScene());
        }
    }

    // You can also call this directly from a UnityEvent (like a button or door finish)
    public void LoadNextSceneNow()
    {
        if (!isTransitioning)
        {
            isTransitioning = true;
            StartCoroutine(TransitionToScene());
        }
    }

    private IEnumerator TransitionToScene()
    {
        // Trigger Meta's built-in screen fade if OVRScreenFade is on CenterEyeAnchor
        OVRScreenFade screenFade = FindFirstObjectByType<OVRScreenFade>();
        if (screenFade != null)
        {
            screenFade.FadeOut();
        }

        yield return new WaitForSeconds(fadeDuration);

        // Loads Scene 2 cleanly, automatically using Scene 2's own 1.5-scaled Camera Rig!
        SceneManager.LoadScene(nextSceneName);
    }
}
