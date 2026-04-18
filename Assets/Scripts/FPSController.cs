using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FPSController : MonoBehaviour
{
    // references
    CharacterController controller;
    [SerializeField] GameObject cam;
    [SerializeField] Transform gunHold;
    [SerializeField] Gun initialGun;

    // stats
    [SerializeField] float movementSpeed = 2.0f;
    [SerializeField] float lookSensitivityX = 1.0f;
    [SerializeField] float lookSensitivityY = 1.0f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpForce = 10;

    // private variables
    Vector3 origin;
    Vector3 velocity;
    bool grounded;
    float xRotation;
    List<Gun> equippedGuns = new List<Gun>();
    int gunIndex = 0;
    Gun currentGun = null;

    // new input system variables
    Vector2 moveInput;
    Vector2 lookInput;
    bool jumpPressed;
    bool shootPressed;
    bool shootHeld;
    bool altFirePressed;

    // properties
    public GameObject Cam { get { return cam; } }

    private void Awake()
    {

    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        if (initialGun != null)
            AddGun(initialGun);

        origin = transform.position;
    }

    void Update()
    {
        Movement();
        Look();
        HandleSwitchGun();
        FireGun();

        Vector3 noVelocity = new Vector3(0, velocity.y, 0);
        velocity = Vector3.Lerp(velocity, noVelocity, 5 * Time.deltaTime);

        jumpPressed = false;
        shootPressed = false;
        altFirePressed = false;
    }

    void Movement()
    {
        grounded = controller.isGrounded;

        if (grounded && velocity.y < 0)
        {
            velocity.y = -1;
        }

        Vector2 movement = GetPlayerMovementVector();
        Vector3 move = transform.right * movement.x + transform.forward * movement.y;
        controller.Move(move * movementSpeed * Time.deltaTime);

        if (jumpPressed && grounded)
        {
            velocity.y += Mathf.Sqrt(jumpForce * -1 * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        Vector2 looking = GetPlayerLook();
        float lookX = looking.x * lookSensitivityX * Time.deltaTime;
        float lookY = looking.y * lookSensitivityY * Time.deltaTime;

        xRotation -= lookY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * lookX);
    }

    void HandleSwitchGun()
    {
        if (equippedGuns.Count == 0)
            return;

        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            gunIndex++;
            if (gunIndex > equippedGuns.Count - 1)
                gunIndex = 0;

            EquipGun(equippedGuns[gunIndex]);
        }

        else if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            gunIndex--;
            if (gunIndex < 0)
                gunIndex = equippedGuns.Count - 1;

            EquipGun(equippedGuns[gunIndex]);
        }
    }


    void FireGun()
    {
        if (currentGun == null)
            return;

        if (GetPressFire())
        {
            currentGun?.AttemptFire();
        }
        else if (GetHoldFire())
        {
            if (currentGun.AttemptAutomaticFire())
                currentGun?.AttemptFire();
        }

        if (GetPressAltFire())
        {
            currentGun?.AttemptAltFire();
        }
    }

    void EquipGun(Gun g)
    {
        currentGun?.Unequip();
        currentGun?.gameObject.SetActive(false);

        g.gameObject.SetActive(true);
        g.transform.parent = gunHold;
        g.transform.localPosition = Vector3.zero;
        currentGun = g;

        g.Equip(this);
    }

    public void AddGun(Gun g)
    {
        equippedGuns.Add(g);
        gunIndex = equippedGuns.Count - 1;
        EquipGun(g);
    }

    public void IncreaseAmmo(int amount)
    {
        currentGun.AddAmmo(amount);
    }

    public void Respawn()
    {
        transform.position = origin;
    }

    // Input methods
    bool GetPressFire()
    {
        return shootPressed;
    }

    bool GetHoldFire()
    {
        return shootHeld;
    }

    bool GetPressAltFire()
    {
        return altFirePressed;
    }

    Vector2 GetPlayerMovementVector()
    {
        return moveInput;
    }

    Vector2 GetPlayerLook()
    {
        return lookInput;
    }

    // Send Messages callbacks
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
            jumpPressed = true;
    }

    public void OnShoot(InputValue value)
    {
        if (value.isPressed)
            shootPressed = true;

        shootHeld = value.isPressed;
    }

    public void OnAltFire(InputValue value)
    {
        if (value.isPressed)
            altFirePressed = true;
    }

    // Collision methods
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.GetComponent<Damager>())
        {
            var collisionPoint = hit.collider.ClosestPoint(transform.position);
            var knockbackAngle = (transform.position - collisionPoint).normalized;
            velocity = (20 * knockbackAngle);
        }

        if (hit.gameObject.GetComponent<KillZone>())
        {
            Respawn();
        }
    }
}
