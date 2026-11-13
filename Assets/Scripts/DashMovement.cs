
using UnityEngine;
using UnityEngine.InputSystem;

public class DashMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform xrOrigin;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private InputActionReference dashAction;

    [Header("Dash Settings")]
    [SerializeField] private float dashDistance = 2f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private LayerMask obstacleLayers = ~0;

    private float nextDashTime;

    void OnEnable()
    {
        // Enable the dash button input.
        if (dashAction != null && dashAction.action != null)
        {
            dashAction.action.Enable();
        }
    }

    void Update()
    {
        if (dashAction == null || dashAction.action == null)
            return;

        // Dash when the player presses B.
        if (dashAction.action.WasPressedThisFrame() &&
            Time.time >= nextDashTime)
        {
            Dash();
        }

        // Press P to test the dash without the headset.
#if UNITY_EDITOR
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame &&
            Time.time >= nextDashTime)
        {
            Dash();
        }
#endif
    }

    void Dash()
    {
        if (xrOrigin == null || playerCamera == null ||
            characterController == null)
        {
            Debug.LogWarning("Dash references are missing.");
            return;
        }

        // Dash in the direction the player is looking.
        Vector3 direction = playerCamera.forward;
        direction.y = 0f;
        direction.Normalize();

        if (direction.sqrMagnitude < 0.01f)
            return;

        Vector3 start = characterController.transform.position;
        float radius = characterController.radius;

        float height = Mathf.Max(
            characterController.height,
            radius * 2f
        );

        Vector3 bottom = start +
            characterController.center +
            Vector3.up * (-height / 2f + radius);

        Vector3 top = start +
            characterController.center +
            Vector3.up * (height / 2f - radius);

        float safeDistance = dashDistance;

        // Stop the dash before hitting a wall.
        if (Physics.CapsuleCast(
            bottom,
            top,
            radius,
            direction,
            out RaycastHit hit,
            dashDistance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore))
        {
            safeDistance = Mathf.Max(
                0f,
                hit.distance - 0.1f
            );
        }

        if (safeDistance <= 0f)
            return;

        // Move the XR Origin forward.
        characterController.enabled = false;

        xrOrigin.position += direction * safeDistance;

        characterController.enabled = true;

        nextDashTime = Time.time + dashCooldown;

        Debug.Log("Player dashed!");
    }
}
