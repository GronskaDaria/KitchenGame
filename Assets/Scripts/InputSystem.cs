using UnityEngine;
using UnityEngine.InputSystem;

public class InputSystem : MonoBehaviour
{
    private Rigidbody rb;
    private PlayerInputActions playerInputActions;
    
    private float SPEED = 7f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        playerInputActions.Player.Jump.performed += Jump;
        playerInputActions.Player.Movement.performed += Movement_performed;
        playerInputActions.Player.Enable();
    }

    private void OnDisable()
    {
        playerInputActions.Player.Disable();
        playerInputActions.Player.Jump.performed -= Jump;
        playerInputActions.Player.Movement.performed -= Movement_performed;
    }

    private void FixedUpdate()
    {
        Vector2 movement = playerInputActions.Player.Movement.ReadValue<Vector2>();
        rb.AddForce(new Vector3(movement.x, 0, movement.y) * SPEED, ForceMode.Force);
    }
    private void Movement_performed(InputAction.CallbackContext context)
    {
        Vector2 movement = context.ReadValue<Vector2>();
        rb.AddForce(new Vector3(movement.x, 0, movement.y) * SPEED, ForceMode.Force);
    }
    
    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            rb.AddForce(Vector3.up * SPEED, ForceMode.Impulse);
        }
    }
}
