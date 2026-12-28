using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_control : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private CharacterController controller;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    private float verticalRotation = 0f;
    public bool Walking = false;

    private void Move()
    {
        Vector3 moveInput = moveAction.action.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        moveDirection = transform.TransformDirection(moveDirection).normalized;
        if (moveInput.x == 0f && moveInput.y == 0f)
        {
            Walking = false;
        } else
        {
            Walking = true;
            controller.Move(moveDirection * speed * Time.deltaTime);
        }
    }

    private void Look()
    {
        Vector2 mouseDelta = lookAction.action.ReadValue<Vector2>();
        
        verticalRotation += mouseDelta.y * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -85f, 85f);

        transform.Rotate(Vector3.up * mouseDelta.x * mouseSensitivity);
        playerCamera.transform.localRotation = Quaternion.Euler(-verticalRotation, 0f, 0f);
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Move();
        Look();
    }
}
