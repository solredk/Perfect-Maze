using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveInput;
    [SerializeField] private float MoveSpeed = 5f;

    private void Update()
    {
        transform.Translate(new Vector3(moveInput.x, moveInput.y, 0) * Time.deltaTime * MoveSpeed);
    }
    public void DoMoving(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
