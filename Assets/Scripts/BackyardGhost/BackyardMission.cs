using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Backyard ghost mission: handles "caught by the ghost" -> fade out -> respawn by the door -> fade in.
/// The key and the locked door use the project's existing scripts
/// (CollectibleRustyKey + InventoryManager, and DoorTrigger set to require the Rusty Key),
/// and the rusty key stays in the inventory after a respawn.
/// Put ONE of these in the yard scene.
/// </summary>
public class BackyardMission : MonoBehaviour
{
    public static BackyardMission Instance { get; private set; }

    /// <summary>Fired while the screen is black after a catch. Ghosts listen to this to reset.</summary>
    public static event Action PlayerRespawned;

    [Header("Player (VR rig)")]
    [Tooltip("Root of the rig that moves around: XR Origin (XR Rig) / OVRCameraRig. " +
             "If empty, the head camera's root object is used.")]
    [SerializeField] private Transform playerRig;

    [Tooltip("The player's head camera (Main Camera inside the rig). Uses Camera.main if empty.")]
    [SerializeField] private Transform playerHead;

    [Header("Respawn")]
    [Tooltip("Empty GameObject placed ON THE GROUND just outside the backyard door. " +
             "Its blue arrow (Z) is the direction the player will face after respawning.")]
    [SerializeField] private Transform respawnPoint;

    [Tooltip("Optional: CanvasGroup on a black full-screen image (see setup notes). Leave empty for no fade.")]
    [SerializeField] private CanvasGroup fadeOverlay;

    [SerializeField] private float fadeDuration = 0.4f;
    [Tooltip("How long the screen stays black before fading back in.")]
    [SerializeField] private float blackHoldTime = 0.6f;

    [Tooltip("Optional: sound played when the ghost catches the player.")]
    [SerializeField] private AudioSource caughtSound;

    [Header("Events (hook up anything extra in the Inspector)")]
    public UnityEvent onPlayerCaught;
    public UnityEvent onPlayerRespawned;

    public bool IsRespawning { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("There is more than one BackyardMission in the scene. Only one should exist.", this);
        }
        Instance = this;

        if (playerHead == null && Camera.main != null)
        {
            playerHead = Camera.main.transform;
        }

        if (playerRig == null && playerHead != null)
        {
            playerRig = playerHead.root;
            Debug.Log($"BackyardMission: Player Rig not assigned, using '{playerRig.name}'. " +
                      "Assign your XR Origin in the Inspector if that's not right.", this);
        }

        if (playerHead == null || playerRig == null)
        {
            Debug.LogError("BackyardMission: couldn't find the player. Assign Player Rig and Player Head in the Inspector.", this);
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
            fadeOverlay.interactable = false;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------------------------------------------------------------- Player position helpers

    /// <summary>Where the player is standing: head position on the X/Z plane, rig height for Y.</summary>
    public Vector3 PlayerFloorPosition
    {
        get
        {
            if (playerHead == null) return transform.position;
            float y = playerRig != null ? playerRig.position.y : playerHead.position.y;
            return new Vector3(playerHead.position.x, y, playerHead.position.z);
        }
    }

    /// <summary>Flat (ignores height) distance from a point to the player.</summary>
    public float HorizontalDistanceToPlayer(Vector3 point)
    {
        if (playerHead == null) return float.MaxValue;
        Vector3 head = playerHead.position;
        float dx = head.x - point.x;
        float dz = head.z - point.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    // ---------------------------------------------------------------- Caught / respawn

    /// <summary>Called by a ghost when it reaches the player. Not instant death: fade, respawn at the door, try again.</summary>
    public void CatchPlayer()
    {
        if (IsRespawning) return;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        IsRespawning = true;

        onPlayerCaught?.Invoke();
        if (caughtSound != null) caughtSound.Play();

        yield return Fade(0f, 1f);

        TeleportPlayerTo(respawnPoint);

        // Screen is black: let ghosts go back to their start spots now so the player doesn't see them pop.
        PlayerRespawned?.Invoke();
        onPlayerRespawned?.Invoke();

        yield return new WaitForSecondsRealtime(blackHoldTime);
        yield return Fade(1f, 0f);

        IsRespawning = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeOverlay == null || fadeDuration <= 0f)
        {
            if (fadeOverlay != null) fadeOverlay.alpha = to;
            yield break;
        }

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }
        fadeOverlay.alpha = to;
    }

    /// <summary>
    /// Moves a VR rig so the player's HEAD ends up standing on the target, facing the target's forward.
    /// (Just setting the rig's position isn't enough in VR, because the player is usually
    /// standing somewhere other than the exact centre of their play space.)
    /// </summary>
    private void TeleportPlayerTo(Transform target)
    {
        if (target == null)
        {
            Debug.LogError("BackyardMission: no Respawn Point assigned, can't respawn the player.", this);
            return;
        }
        if (playerRig == null || playerHead == null) return;

        // A CharacterController on the rig (common with XR locomotion) overrides position changes, so pause it.
        CharacterController controller = playerRig.GetComponent<CharacterController>();
        bool controllerWasEnabled = controller != null && controller.enabled;
        if (controller != null) controller.enabled = false;

        // 1) Turn the rig around the head so the player ends up looking where the respawn point faces.
        Vector3 headForward = Vector3.ProjectOnPlane(playerHead.forward, Vector3.up);
        Vector3 targetForward = Vector3.ProjectOnPlane(target.forward, Vector3.up);
        if (headForward.sqrMagnitude > 0.001f && targetForward.sqrMagnitude > 0.001f)
        {
            float yaw = Vector3.SignedAngle(headForward, targetForward, Vector3.up);
            playerRig.RotateAround(playerHead.position, Vector3.up, yaw);
        }

        // 2) Slide the rig so the head (on the floor plane) lands exactly on the target.
        Vector3 headOffset = playerHead.position - playerRig.position;
        headOffset.y = 0f;
        playerRig.position = target.position - headOffset;

        Physics.SyncTransforms();

        if (controller != null) controller.enabled = controllerWasEnabled;
    }
}
