using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f;

    private Rigidbody rb;
    private PlayerInputActions inputActions;
    private Vector3 moveDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Gameplay.Enable();
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Disable();
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    void Update()
    {
        Vector2 inputVector = inputActions.Gameplay.Move.ReadValue<Vector2>();
        moveDirection = new Vector3(inputVector.x, 0f, inputVector.y).normalized;
    }

    private void FixedUpdate()
    {
        if(moveDirection.sqrMagnitude > 0.0001f)
        {
            Vector3 targetPosition = rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(targetPosition);

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            Quaternion smoothedRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );
            
            rb.MoveRotation(smoothedRotation);
        }
    }
}
