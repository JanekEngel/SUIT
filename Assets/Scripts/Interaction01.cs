using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Interaction01 : MonoBehaviour
{
    [System.Serializable]
    public class RotationTarget
    {
        public float x, y, z;               // target orientation in degrees (Euler)
        public string digit = "";           // digit shown in the inventory square
        public GameObject inventorySlot;    // top-left square, activated on discovery
    }

    // Discovery popup messages, one per target (in targets order)
    private static readonly string[] DiscoveryMessages =
        { "Nummer 1 entdeckt!", "Nummer 2 entdeckt!", "Nummer 3 entdeckt!" };

    private const float PopupDuration = 3f; // seconds the discovery popup stays visible

    [Header("Rotation Settings")]
    public float rotationThreshold = 5f; // max viewpoint error in deg (viewing-axis spins ignored)
    public RotationTarget[] targets;     // all rotation triggers, active simultaneously

    [Header("Timer Settings")]
    public float countdownDuration = 3f; // hold time per target

    [Header("UI References")]
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI discoveryPopupText;
    public TextMeshProUGUI completeDialogueText;
    public Button continueButton;

    private class TargetState
    {
        public bool isCountingDown;
        public float timer;
        public bool hasDiscovered;
    }

    private TargetState[] states;
    private Quaternion[] expectedRotation;
    private float popupTimer;

    void Start()
    {
        Input.gyro.enabled = true;

        // Initial rotation, far from every target: polar angle 45 deg from the viewing
        // axis, while target polars are 0/90/150 deg (threshold 2 deg) - never starts solved.
        transform.localEulerAngles = new Vector3(45f, 0f, 0f);

        states = new TargetState[targets.Length];
        expectedRotation = new Quaternion[targets.Length];
        for (int i = 0; i < targets.Length; i++)
        {
            states[i] = new TargetState { timer = countdownDuration };

            // Target orientation in world space (object is unparented: local = world)
            Quaternion expectedLocal = Quaternion.Euler(targets[i].x, targets[i].y, targets[i].z);
            expectedRotation[i] = transform.parent != null
                ? transform.parent.rotation * expectedLocal
                : expectedLocal;

            if (targets[i].inventorySlot != null)
            {
                // Digit from the inspector; includeInactive because slots start deactivated
                TextMeshProUGUI digitText = targets[i].inventorySlot.GetComponentInChildren<TextMeshProUGUI>(true);
                if (digitText != null)
                    digitText.text = targets[i].digit;

                targets[i].inventorySlot.SetActive(false);
            }
        }

        // Hide all UI elements at start
        countdownText.gameObject.SetActive(false);
        discoveryPopupText.gameObject.SetActive(false);
        completeDialogueText.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
    }

    void Update()
    {
        // Gyro rate: device space -> Unity space -> camera frame (camera looks along y:180),
        // applied as a world-space rotation.
        Vector3 gyroRate = Input.gyro.rotationRateUnbiased * Mathf.Rad2Deg;
        Vector3 rot = Quaternion.Euler(0, 180, 0) * new Vector3(-gyroRate.x, -gyroRate.y, gyroRate.z) * Time.deltaTime;
        transform.Rotate(rot, Space.World);

        // Check every trigger. Rolling the device around its normal spins the fruit around
        // the viewing axis (world Z); OrientationError ignores that screen-plane spin, so
        // only real viewpoint deviations count against rotationThreshold. The countdown
        // display is updated in the same loop (each iteration only reads its own state).
        bool anyCounting = false;
        for (int i = 0; i < targets.Length; i++)
        {
            bool isCorrect = OrientationError(transform.rotation, expectedRotation[i]) < rotationThreshold;
            UpdateTarget(i, isCorrect);

            if (states[i].isCountingDown)
            {
                anyCounting = true;
                countdownText.text = Mathf.CeilToInt(states[i].timer).ToString();
            }
        }
        if (anyCounting != countdownText.gameObject.activeSelf)
            countdownText.gameObject.SetActive(anyCounting);

        // Discovery popup auto-hide
        if (popupTimer > 0f)
        {
            popupTimer -= Time.deltaTime;
            if (popupTimer <= 0f)
            {
                popupTimer = 0f;
                discoveryPopupText.gameObject.SetActive(false);
            }
        }
    }

    // Orientation error ignoring spins around the viewing axis (world +Z, the axis the
    // game camera looks along): the relative rotation must keep that axis fixed.
    // Screen-plane spins (device-normal roll) keep it fixed (error 0); a wrong viewpoint
    // moves it and is returned in degrees [0, 180].
    private float OrientationError(Quaternion actual, Quaternion expected)
    {
        Quaternion relative = actual * Quaternion.Inverse(expected);
        return Vector3.Angle(relative * Vector3.forward, Vector3.forward);
    }

    private void UpdateTarget(int index, bool isCorrect)
    {
        TargetState state = states[index];

        if (isCorrect && !state.hasDiscovered)
        {
            if (!state.isCountingDown)
            {
                state.isCountingDown = true;
                state.timer = countdownDuration;
            }

            state.timer -= Time.deltaTime;

            if (state.timer <= 0f)
            {
                state.timer = 0f;
                state.hasDiscovered = true;
                state.isCountingDown = false;
                OnDiscovered(index);
            }
        }
        else if (state.isCountingDown) // hasDiscovered implies !isCountingDown
        {
            // Orientation left the target - reset timer
            state.isCountingDown = false;
            state.timer = countdownDuration;
        }
    }

    private void OnDiscovered(int index)
    {
        // Inventory: the digit square appears and stays
        if (targets[index].inventorySlot != null)
            targets[index].inventorySlot.SetActive(true);

        bool allDiscovered = true;
        foreach (TargetState s in states)
            if (!s.hasDiscovered) { allDiscovered = false; break; }

        if (allDiscovered)
        {
            // Last discovery: no popup, permanent completion screen instantly
            popupTimer = 0f;
            discoveryPopupText.gameObject.SetActive(false);
            completeDialogueText.gameObject.SetActive(true);
            continueButton.gameObject.SetActive(true);
            return;
        }

        // Discovery popup with the hardcoded message, auto-hides after PopupDuration
        discoveryPopupText.text = DiscoveryMessages[index % DiscoveryMessages.Length];
        discoveryPopupText.gameObject.SetActive(true);
        popupTimer = PopupDuration;
    }

    // --- Debug orientation readout (OnGUI draws on screen; no scene UI needed) ---
    private const bool ShowDebugOrientation = false;

    void OnGUI()
    {
        if (!ShowDebugOrientation)
            return;

        Vector3 e = transform.localEulerAngles;
        string text = string.Format("X {0:0.0}  Y {1:0.0}  Z {2:0.0}\nPolar {3:0.0}",
            Mathf.DeltaAngle(0f, e.x), Mathf.DeltaAngle(0f, e.y), Mathf.DeltaAngle(0f, e.z),
            PolarAngleFromViewingAxis(transform.forward));

        if (expectedRotation != null)
        {
            text += "\nErr";
            for (int i = 0; i < expectedRotation.Length; i++)
                text += string.Format("  T{0} {1:0.0}", i + 1, OrientationError(transform.rotation, expectedRotation[i]));
        }

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 36;
        style.normal.textColor = Color.yellow;
        GUI.Label(new Rect(20, Screen.height - 170, Screen.width - 40, 160), text, style);
    }

    // Angle between a world direction and the viewing axis (world +Z), degrees [0, 180].
    // Used by the debug readout only.
    private float PolarAngleFromViewingAxis(Vector3 worldDirection)
    {
        return Mathf.Acos(Mathf.Clamp(Vector3.Dot(worldDirection.normalized, Vector3.forward), -1f, 1f)) * Mathf.Rad2Deg;
    }

    public void ContinueButtonClicked()
    {
        SceneManager.LoadScene("MainScene");
    }
}
