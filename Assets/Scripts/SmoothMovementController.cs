
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

public class SmoothMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private ContinuousMoveProvider moveProvider;
    [SerializeField] private InputActionReference moveAction;

    [Header("Speed Settings")]
    [SerializeField] private float maxSpeed = 2.0f;
    [SerializeField] private float acceleration = 3.0f;
    [SerializeField] private float deceleration = 5.0f;

    private float currentSpeed = 0f;

    void Update()
    {
        if (moveProvider == null || moveAction == null ||
            moveAction.action == null)
            return;

        Vector2 joystickInput =
            moveAction.action.ReadValue<Vector2>();

        float targetSpeed = joystickInput.sqrMagnitude > 0.01f
            ? maxSpeed
            : 0f;

        float speedChange = targetSpeed > currentSpeed
            ? acceleration
            : deceleration;

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            speedChange * Time.deltaTime
        );

        moveProvider.moveSpeed = currentSpeed;
    }

    void OnDisable()
    {
        if (moveProvider != null)
            moveProvider.moveSpeed = 0f;
    }
}
