// The Hollow Manor - Comfort Settings
// Milestone 5 comfort feature (Iris Meneses Valencia)
//
// Lets the player change comfort options in VR:
//   - Comfort vignette level: Off / Low / Medium / High
//       Left controller MENU button (≡)   |  Keyboard V (Editor testing)
//   - Turning style: Snap turn / Smooth turn
//       Left THUMBSTICK click              |  Keyboard T (Editor testing)
//
// NO SCENE SETUP NEEDED: a "Comfort Manager" is created automatically when the game
// starts and survives room transitions (DontDestroyOnLoad). After each scene load it
// re-attaches the vignette to the new XR Origin and re-applies the turning style.
//
// Settings are saved with PlayerPrefs, so they stay the same next time the game opens.
// The public methods (SetComfortLevel, SetVignetteEnabled, SetSmoothTurn, ...) can also
// be hooked up to UI Buttons / Toggles / Dropdowns if the team adds a settings menu.

using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

namespace HollowManor.Comfort
{
    public enum ComfortLevel { Off = 0, Low = 1, Medium = 2, High = 3 }
    public enum TurnMode { Snap = 0, Smooth = 1 }

    [Serializable] public class ComfortStatusEvent : UnityEvent<string> { }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(ComfortVignette))]
    public class ComfortSettings : MonoBehaviour
    {
        public static ComfortSettings Instance { get; private set; }

        [Header("Comfort vignette")]
        public ComfortLevel comfortLevel = ComfortLevel.Medium;
        [Range(0f, 1f)] public float lowStrength = 0.35f;
        [Range(0f, 1f)] public float mediumStrength = 0.65f;
        [Range(0f, 1f)] public float highStrength = 1f;

        [Header("Turning")]
        public TurnMode turnMode = TurnMode.Snap;

        [Header("Controller shortcuts (bindings can be changed here)")]
        public InputAction cycleComfortAction = MakeButton("Cycle Comfort Level",
            "<XRController>{LeftHand}/{MenuButton}",
            "<XRController>{LeftHand}/menu",
            "<Keyboard>/v");

        public InputAction toggleTurnModeAction = MakeButton("Toggle Turn Mode",
            "<XRController>{LeftHand}/{Primary2DAxisClick}",
            "<XRController>{LeftHand}/thumbstickClicked",
            "<Keyboard>/t");

        [Header("Other")]
        [Tooltip("Save the player's choices between play sessions.")]
        public bool rememberSettings = true;

        [Tooltip("Optional: send the status text to a TextMeshPro / UI Text (drag it in and pick 'text').")]
        public ComfortStatusEvent onStatusChanged = new ComfortStatusEvent();

        public ComfortVignette Vignette { get; private set; }

        public string StatusText =>
            $"Comfort vignette: {comfortLevel}   |   Turning: {(turnMode == TurnMode.Snap ? "Snap" : "Smooth")}";

        const string PrefLevel = "HollowManor.Comfort.Level";
        const string PrefTurn = "HollowManor.Comfort.TurnMode";
        const float ButtonCooldown = 0.3f;

        ComfortLevel lastOnLevel = ComfortLevel.Medium;
        float lastCycleTime = -10f;
        float lastTurnToggleTime = -10f;
        bool isDuplicate;

        // ---------- Automatic creation ----------

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CreateAutomatically()
        {
            if (FindFirstObjectByType<ComfortSettings>() != null) return;
            var go = new GameObject("Comfort Manager");
            go.AddComponent<ComfortSettings>(); // also adds ComfortVignette (RequireComponent)
        }

        static InputAction MakeButton(string actionName, params string[] bindings)
        {
            var action = new InputAction(actionName, InputActionType.Button);
            foreach (string path in bindings) action.AddBinding(path);
            return action;
        }

        // ---------- Unity lifecycle ----------

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                isDuplicate = true;
                Destroy(gameObject); // keep only one across scenes
                return;
            }
            Instance = this;
            if (transform.parent != null) transform.SetParent(null);
            DontDestroyOnLoad(gameObject);

            Vignette = GetComponent<ComfortVignette>();
            if (Vignette == null) Vignette = gameObject.AddComponent<ComfortVignette>();

            if (rememberSettings)
            {
                comfortLevel = (ComfortLevel)Mathf.Clamp(PlayerPrefs.GetInt(PrefLevel, (int)comfortLevel), 0, 3);
                turnMode = (TurnMode)Mathf.Clamp(PlayerPrefs.GetInt(PrefTurn, (int)turnMode), 0, 1);
            }
            if (comfortLevel != ComfortLevel.Off) lastOnLevel = comfortLevel;
        }

        void OnEnable()
        {
            if (isDuplicate) return;
            SceneManager.sceneLoaded += OnSceneLoaded;
            cycleComfortAction.performed += OnCyclePressed;
            toggleTurnModeAction.performed += OnTurnTogglePressed;
            cycleComfortAction.Enable();
            toggleTurnModeAction.Enable();
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            cycleComfortAction.performed -= OnCyclePressed;
            toggleTurnModeAction.performed -= OnTurnTogglePressed;
            cycleComfortAction.Disable();
            toggleTurnModeAction.Disable();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            if (isDuplicate) return;
            ApplyComfort(false);
            ApplyTurnMode();
            Announce();
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // New room = new XR Origin. Re-attach everything to it.
            if (Vignette != null) Vignette.Rebind();
            ApplyComfort(false);
            ApplyTurnMode();
        }

        // ---------- Input ----------

        void OnCyclePressed(InputAction.CallbackContext ctx) => TryCycle();
        void OnTurnTogglePressed(InputAction.CallbackContext ctx) => TryToggleTurn();

        void TryCycle()
        {
            if (Time.unscaledTime - lastCycleTime < ButtonCooldown) return;
            lastCycleTime = Time.unscaledTime;
            CycleComfortLevel();
        }

        void TryToggleTurn()
        {
            if (Time.unscaledTime - lastTurnToggleTime < ButtonCooldown) return;
            lastTurnToggleTime = Time.unscaledTime;
            ToggleTurnMode();
        }

        // Backup controller reading through Unity's XR input API. This works with any
        // OpenXR controller profile (Quest Link, Air Link or a Quest build), even if the
        // Input System binding names above don't match the controller layout.
        bool prevMenu, prevStickClick, loggedController;

        void Update()
        {
            if (isDuplicate) return;
            UnityEngine.XR.InputDevice left = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.LeftHand);
            if (!left.isValid) return;

            if (!loggedController)
            {
                loggedController = true;
                Debug.Log("[ComfortSettings] Left controller detected: " + left.name +
                          ". Menu button = vignette level, thumbstick click = turn style.", this);
            }

            bool menu = left.TryGetFeatureValue(UnityEngine.XR.CommonUsages.menuButton, out bool m) && m;
            bool click = left.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxisClick, out bool c) && c;

            if (menu && !prevMenu) TryCycle();
            if (click && !prevStickClick) TryToggleTurn();
            prevMenu = menu;
            prevStickClick = click;
        }

        // ---------- Public API (usable from UI events) ----------

        /// <summary>0 = Off, 1 = Low, 2 = Medium, 3 = High. Works with a UI Dropdown.</summary>
        public void SetComfortLevel(int level)
        {
            comfortLevel = (ComfortLevel)Mathf.Clamp(level, 0, 3);
            if (comfortLevel != ComfortLevel.Off) lastOnLevel = comfortLevel;
            ApplyComfort(true);
            Save();
            Announce();
        }

        public void CycleComfortLevel() => SetComfortLevel(((int)comfortLevel + 1) % 4);

        /// <summary>For a UI Toggle: on = last used level (Medium by default), off = Off.</summary>
        public void SetVignetteEnabled(bool on) => SetComfortLevel(on ? (int)lastOnLevel : (int)ComfortLevel.Off);

        /// <summary>0 = Snap, 1 = Smooth. Works with a UI Dropdown.</summary>
        public void SetTurnMode(int mode)
        {
            turnMode = (TurnMode)Mathf.Clamp(mode, 0, 1);
            ApplyTurnMode();
            Save();
            Announce();
        }

        /// <summary>For a UI Toggle: on = smooth turning, off = snap turning.</summary>
        public void SetSmoothTurn(bool smooth) => SetTurnMode(smooth ? 1 : 0);

        public void ToggleTurnMode() => SetTurnMode(turnMode == TurnMode.Snap ? 1 : 0);

        // ---------- Internals ----------

        float StrengthFor(ComfortLevel level)
        {
            switch (level)
            {
                case ComfortLevel.Low: return lowStrength;
                case ComfortLevel.Medium: return mediumStrength;
                case ComfortLevel.High: return highStrength;
                default: return 0f;
            }
        }

        void ApplyComfort(bool showPreview)
        {
            if (Vignette == null) return;
            float s = StrengthFor(comfortLevel);
            Vignette.vignetteEnabled = comfortLevel != ComfortLevel.Off;
            Vignette.strength = s;
            if (showPreview && s > 0f) Vignette.Preview(s); // flash it so the player sees the new level
        }

        void ApplyTurnMode()
        {
            bool smooth = turnMode == TurnMode.Smooth;

            // 1) The XRI starter rig's ControllerInputActionManager decides which turn input
            //    (snap or smooth) is active. It lives in the Starter Assets sample assembly,
            //    so it's set by property name to avoid a hard dependency on the sample.
            foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null || mb == this) continue;
                PropertyInfo prop = mb.GetType().GetProperty("smoothTurnEnabled", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null && prop.CanWrite && prop.PropertyType == typeof(bool))
                    prop.SetValue(mb, smooth);
            }

            // 2) Also switch the turn provider components themselves, for rigs without that manager.
            foreach (SnapTurnProvider snap in FindObjectsByType<SnapTurnProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                snap.enabled = !smooth;
            foreach (ContinuousTurnProvider cont in FindObjectsByType<ContinuousTurnProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                cont.enabled = smooth;
        }

        void Save()
        {
            if (!rememberSettings) return;
            PlayerPrefs.SetInt(PrefLevel, (int)comfortLevel);
            PlayerPrefs.SetInt(PrefTurn, (int)turnMode);
            PlayerPrefs.Save();
        }

        void Announce()
        {
            Debug.Log("[ComfortSettings] " + StatusText, this);
            onStatusChanged?.Invoke(StatusText);
        }
    }
}
