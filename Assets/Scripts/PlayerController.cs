using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private Transform cameraTransform;

    [Header("Step Climbing")]
    [SerializeField] private float stepHeight = 1.45f;
    [SerializeField] private float stepSmoothSpeed = 3f;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Vector2 movement;
    private bool movementLocked;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;

        if (locked)
        {
            movement = Vector2.zero;
            rb.linearVelocity = new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );
        }
    }

    private void Update()
    {
        movement = Vector2.zero;

        if (movementLocked || Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            movement.y += 1;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            movement.x += 1;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            movement.x -= 1;

        movement = movement.normalized;
    }

    private void FixedUpdate()
    {
        if (movementLocked)
        {
            rb.linearVelocity = new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );
            return;
        }

        if (cameraTransform == null)
            return;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction =
            (forward * movement.y + right * movement.x).normalized;

        if (direction.sqrMagnitude > 0.01f)
            TryClimbStep(direction);

        Vector3 velocity = direction * moveSpeed;

        rb.linearVelocity = new Vector3(
            velocity.x,
            rb.linearVelocity.y,
            velocity.z
        );
    }

    private void TryClimbStep(Vector3 direction)
    {
        Vector3 feet = rb.position +
            Vector3.up * (capsule.center.y - capsule.height * 0.5f);

        float distance = capsule.radius + 0.15f;

        Vector3 lowOrigin = feet + Vector3.up * 0.08f;
        Vector3 highOrigin = feet + Vector3.up * stepHeight;

        if (!Physics.Raycast(lowOrigin, direction, distance))
            return;

        if (Physics.Raycast(highOrigin, direction, distance))
            return;

        Vector3 landingOrigin =
            feet + direction * distance + Vector3.up * (stepHeight + 0.1f);

        if (!Physics.Raycast(
            landingOrigin,
            Vector3.down,
            out RaycastHit hit,
            stepHeight + 0.2f))
            return;

        if (hit.normal.y < 0.7f)
            return;

        float targetY = hit.point.y -
            (capsule.center.y - capsule.height * 0.5f);

        if (targetY <= rb.position.y + 0.02f ||
            targetY > rb.position.y + stepHeight)
            return;

        Vector3 targetPosition = rb.position;

        targetPosition.y = Mathf.MoveTowards(
            rb.position.y,
            targetY,
            stepSmoothSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(targetPosition);
    }
}
