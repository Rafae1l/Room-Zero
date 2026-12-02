
using UnityEngine;
using TMPro;

public class SecurityKeypadManager : MonoBehaviour
{
    [Header("Keypad Settings")]
    public string correctCode = "4729";
    public TMP_Text keypadDisplayText;

    [Header("Cabinet")]
    public Transform cabinetDoorHinge;
    public float cabinetOpenAngle = 90f;

    [Header("Keypad Audio")]
    [SerializeField] private AudioSource keypadAudioSource;
    [SerializeField] private AudioClip correctCodeClip;
    [SerializeField] private AudioClip wrongCodeClip;


    private string enteredCode = "";
    private bool powerRestored = false;
    private bool unlocked = false;

    private void Start()
    {
        //Keep the keypad locked until power is restored
        powerRestored = false;
        unlocked = false;
        enteredCode = "";

        UpdateDisplay("POWER OFF");
    }

    public void ActivateKeypad()
    {
        if (powerRestored)
            return;

        powerRestored = true;
        enteredCode = "";

        UpdateDisplay("ENTER CODE");
        Debug.Log("Security keypad activated!");
    }

    public void PressDigit(string digit)
    {
        if (!powerRestored || unlocked)
            return;

        if (digit.Length != 1 || !char.IsDigit(digit[0]))
            return;

        if (enteredCode.Length >= 4)
            return;

        enteredCode += digit;

        //Show entered digits
        UpdateDisplay(enteredCode);

        Debug.Log("Keypad input: " + enteredCode);
    }

    public void ClearCode()
    {
        if (!powerRestored || unlocked)
            return;

        enteredCode = "";
        UpdateDisplay("ENTER CODE");

        Debug.Log("Keypad cleared.");
    }

    public void SubmitCode()
    {
        if (!powerRestored || unlocked)
            return;

        if (enteredCode == correctCode)
        {
            unlocked = true;

            UpdateDisplay("ACCESS GRANTED");
            OpenCabinet();
            if (keypadAudioSource != null && correctCodeClip != null) keypadAudioSource.PlayOneShot(correctCodeClip);

            

            Debug.Log("Correct code! Cabinet unlocked.");
        }
        else
        {
            UpdateDisplay("INVALID CODE");
            enteredCode = "";
            if (keypadAudioSource != null && wrongCodeClip != null) keypadAudioSource.PlayOneShot(wrongCodeClip);


            Debug.Log("Incorrect security code.");
        }
    }

    private void OpenCabinet()
    {
        if (cabinetDoorHinge != null)
        {
            cabinetDoorHinge.localRotation =
                Quaternion.Euler(0, cabinetOpenAngle, 0);
        }
    }

    private void UpdateDisplay(string message)
    {
        if (keypadDisplayText != null)
        {
            keypadDisplayText.text = message;
        }
    }

    #if UNITY_EDITOR

        [ContextMenu("TEST - Press 1")]
        private void Test1() { if (Application.isPlaying) PressDigit("1"); }

        [ContextMenu("TEST - Press 2")]
        private void Test2() { if (Application.isPlaying) PressDigit("2"); }

        [ContextMenu("TEST - Press 3")]
        private void Test3() { if (Application.isPlaying) PressDigit("3"); }

        [ContextMenu("TEST - Press 4")]
        private void Test4() { if (Application.isPlaying) PressDigit("4"); }

        [ContextMenu("TEST - Press 5")]
        private void Test5() { if (Application.isPlaying) PressDigit("5"); }

        [ContextMenu("TEST - Press 6")]
        private void Test6() { if (Application.isPlaying) PressDigit("6"); }

        [ContextMenu("TEST - Press 7")]
        private void Test7() { if (Application.isPlaying) PressDigit("7"); }

        [ContextMenu("TEST - Press 8")]
        private void Test8() { if (Application.isPlaying) PressDigit("8"); }

        [ContextMenu("TEST - Press 9")]
        private void Test9() { if (Application.isPlaying) PressDigit("9"); }

        [ContextMenu("TEST - Press 0")]
        private void Test0() { if (Application.isPlaying) PressDigit("0"); }

        [ContextMenu("TEST - CLR")]
        private void TestClear() { if (Application.isPlaying) ClearCode(); }

        [ContextMenu("TEST - OK")]
        private void TestSubmit() { if (Application.isPlaying) SubmitCode(); }

    #endif
}
