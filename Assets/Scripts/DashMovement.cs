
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

    void Update()
    {
        if (dashAction == null || dashAction.action == null)
            return;

        if (dashAction.action.WasPressedThisFrame()
            && Time.time >= nextDashTime)
        {
            Dash();
        }
    }

    void Dash()
    {
        if (xrOrigin == null || playerCamera == null ||
            characterController == null)
            return;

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

        // Temporarily disable the controller
        // to reposition the XR rig.
        characterController.enabled = false;

        xrOrigin.position += direction * safeDistance;

        characterController.enabled = true;

        nextDashTime = Time.time + dashCooldown;
    }
}
