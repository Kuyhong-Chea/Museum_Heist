using UnityEngine;
using UnityEngine.InputSystem;

// Moves the player: WASD to walk, mouse to look, Shift to sprint, Ctrl (or C) to crouch.
public class PlayerController : MonoBehaviour
{
    [Header("Speeds (metres per second)")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float crouchSpeed = 1.8f;
    public float gravity = -20f;

    [Header("Height")]
    public float standHeight = 1.8f;
    public float crouchHeight = 0.9f;
    public float crouchChangeSpeed = 6f;

    [Header("Mouse look")]
    public Transform cameraHolder;          // the child object that holds the camera
    public float mouseSensitivity = 0.12f;
    public float caughtTurnSpeed = 600f;    // how fast the view turns to the guard when caught (degrees per second)

    // Other scripts read these
    [HideInInspector] public bool isCrouching = false;
    [HideInInspector] public bool isSprinting = false;
    [HideInInspector] public bool isInHideSpot = false;   // set by HideSpot

    CharacterController controller;
    float cameraAngle;    // how far the camera looks up or down
    float fallSpeed;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;   // keep the mouse in the middle of the screen
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // the game is paused or over

        if (GameManager.Instance.isCaught)
        {
            LookAtGuard();   // the player can't move while the guard punches
            return;
        }

        Look();
        Crouch();
        Move();
    }

    // The player is hidden when they crouch inside a hiding box
    public bool IsHidden()
    {
        return isInHideSpot && isCrouching;
    }

    void Look()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseSensitivity;

        // Left and right: turn the whole body
        transform.Rotate(0f, mouse.x, 0f);

        // Up and down: tilt only the camera (Clamp stops it from flipping over)
        cameraAngle = Mathf.Clamp(cameraAngle - mouse.y, -80f, 80f);
        cameraHolder.localEulerAngles = new Vector3(cameraAngle, 0f, 0f);
    }

    // Turns the camera a little every frame until it points at the guard's face
    void LookAtGuard()
    {
        Vector3 toGuard = GameManager.Instance.guard.eyes.position - cameraHolder.position;
        Quaternion wantedRotation = Quaternion.LookRotation(toGuard);
        cameraHolder.rotation = Quaternion.RotateTowards(cameraHolder.rotation, wantedRotation, caughtTurnSpeed * Time.deltaTime);
    }

    void Crouch()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed || keyboard.cKey.isPressed)
        {
            isCrouching = true;
        }
        else if (isCrouching && CanStandUp())
        {
            isCrouching = false;
        }

        // Change the height a little every frame, so it looks smooth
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

        // 1. Which way do the keys point?
        float forward = 0f;
        float right = 0f;
        if (keyboard.wKey.isPressed) forward += 1f;
        if (keyboard.sKey.isPressed) forward -= 1f;
        if (keyboard.dKey.isPressed) right += 1f;
        if (keyboard.aKey.isPressed) right -= 1f;

        // 2. How fast? (you can only sprint forwards, and not while crouching)
        isSprinting = keyboard.leftShiftKey.isPressed && forward > 0f && !isCrouching;

        float speed = walkSpeed;
        if (isCrouching) speed = crouchSpeed;
        if (isSprinting) speed = sprintSpeed;

        // 3. Walk (ClampMagnitude stops you from going faster diagonally)
        Vector3 direction = transform.forward * forward + transform.right * right;
        Vector3 movement = Vector3.ClampMagnitude(direction, 1f) * speed;

        // 4. Gravity pulls the player down
        if (controller.isGrounded && fallSpeed < 0f) fallSpeed = -2f;
        fallSpeed += gravity * Time.deltaTime;
        movement.y = fallSpeed;

        controller.Move(movement * Time.deltaTime);
    }

    // Checks the space above the player: if something is there (like the top of a box), they can't stand up
    bool CanStandUp()
    {
        Vector3 start = transform.position + Vector3.up * 0.5f;
        float distance = standHeight - 0.8f;
        RaycastHit hit;
        bool blocked = Physics.SphereCast(start, 0.3f, Vector3.up, out hit, distance,
                                          Physics.AllLayers, QueryTriggerInteraction.Ignore);
        return !blocked;
    }

    // Called by the GameManager to put the player back at the entrance
    public void Teleport(Vector3 position, Quaternion rotation)
    {
        // The CharacterController must be off while we move the player by hand
        controller.enabled = false;
        transform.position = position;
        transform.rotation = rotation;
        controller.enabled = true;

        fallSpeed = 0f;
        cameraAngle = 0f;
        isCrouching = false;
        isInHideSpot = false;
    }
}
