using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Speeds (metres per second)")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float crouchSpeed = 1.8f;
    public float gravity = -20f;

    [Header("Stamina")]
    public float maxStamina = 6f;
    public float staminaRefillSpeed = 0.75f;
    public float staminaToSprintAgain = 2f;

    [Header("Height")]
    public float standHeight = 1.8f;
    public float crouchHeight = 0.9f;
    public float crouchChangeSpeed = 6f;

    [Header("Mouse look")]
    public Transform cameraHolder;
    public float mouseSensitivity = 0.12f;
    public float caughtTurnSpeed = 600f;

    [HideInInspector] public bool isCrouching = false;
    [HideInInspector] public bool isSprinting = false;
    [HideInInspector] public float stamina;
    [HideInInspector] public bool isTired = false;
    [HideInInspector] public bool isInHideSpot = false;

    CharacterController controller;
    float cameraAngle;
    float fallSpeed;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        stamina = maxStamina;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (GameManager.Instance.isCaught)
        {
            LookAtGuard();
            return;
        }

        Look();
        Crouch();
        Move();
    }

    public bool IsHidden()
    {
        return isInHideSpot && isCrouching;
    }

    void Look()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseSensitivity;

        transform.Rotate(0f, mouse.x, 0f);

        cameraAngle = Mathf.Clamp(cameraAngle - mouse.y, -80f, 80f);
        cameraHolder.localEulerAngles = new Vector3(cameraAngle, 0f, 0f);
    }

    void LookAtGuard()
    {
        Vector3 toGuard = GameManager.Instance.guard.eyes.position - cameraHolder.position;
        Quaternion wantedRotation = Quaternion.LookRotation(toGuard);
        cameraHolder.rotation = Quaternion.RotateTowards(cameraHolder.rotation, wantedRotation, caughtTurnSpeed * Time.deltaTime);
    }

    void Crouch()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed || keyboard.cKey.isPressed)
        {
            isCrouching = true;
        }
        else if (isCrouching && CanStandUp())
        {
            isCrouching = false;
        }

        float targetHeight = standHeight;
        if (isCrouching) targetHeight = crouchHeight;

        float height = Mathf.MoveTowards(controller.height, targetHeight, crouchChangeSpeed * Time.deltaTime);
        controller.height = height;
        controller.center = new Vector3(0f, height / 2f, 0f);
        cameraHolder.localPosition = new Vector3(0f, height - 0.15f, 0f);
    }

    void Move()
    {
        Keyboard keyboard = Keyboard.current;

        float forward = 0f;
        float right = 0f;
        if (keyboard.wKey.isPressed) forward += 1f;
        if (keyboard.sKey.isPressed) forward -= 1f;
        if (keyboard.dKey.isPressed) right += 1f;
        if (keyboard.aKey.isPressed) right -= 1f;

        isSprinting = Mouse.current.leftButton.isPressed && forward > 0f && !isCrouching && !isTired;
        UpdateStamina();

        float speed = walkSpeed;
        if (isCrouching) speed = crouchSpeed;
        if (isSprinting) speed = sprintSpeed;

        Vector3 direction = transform.forward * forward + transform.right * right;
        Vector3 movement = Vector3.ClampMagnitude(direction, 1f) * speed;

        if (controller.isGrounded && fallSpeed < 0f) fallSpeed = -2f;
        fallSpeed += gravity * Time.deltaTime;
        movement.y = fallSpeed;

        controller.Move(movement * Time.deltaTime);
    }

    void UpdateStamina()
    {
        if (isSprinting)
        {
            stamina -= Time.deltaTime;
        }
        else
        {
            stamina += staminaRefillSpeed * Time.deltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0f, maxStamina);

        if (stamina <= 0f) isTired = true;
        if (stamina >= staminaToSprintAgain) isTired = false;
    }

    bool CanStandUp()
    {
        Vector3 start = transform.position + Vector3.up * 0.5f;
        float distance = standHeight - 0.8f;
        RaycastHit hit;
        bool blocked = Physics.SphereCast(start, 0.3f, Vector3.up, out hit, distance,
                                          Physics.AllLayers, QueryTriggerInteraction.Ignore);
        return !blocked;
    }

    public void Teleport(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.position = position;
        transform.rotation = rotation;
        controller.enabled = true;

        fallSpeed = 0f;
        cameraAngle = 0f;
        isCrouching = false;
        isInHideSpot = false;
        isTired = false;
        stamina = maxStamina;
    }
}
