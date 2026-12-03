using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float jumpForce = 5f;
    public float moveSpeed = 5f;

    public LayerMask groundMask;
    public float groundDistance = 0.4f;

    private Rigidbody rb;
    private CapsuleCollider capsule;

    private Vector2 moveInput;
    private Vector2 lookInput;

    public Transform cam;
    public float mouseSensitivity = 0.6f;
    private float camRotationX;

    public Gun gun;
    public Melee meleeWeapon;
    private bool isHoldingAttack = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HandleLook();

        if(isHoldingAttack && gun != null){
            gun.Shoot();
        }else if (isHoldingAttack && meleeWeapon != null){
            meleeWeapon.Attack();
        }
    }

    void FixedUpdate(){
        MovePlayer();
    }

    void OnJump(){
        if(IsGrounded()){
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    bool IsGrounded(){
        float halfHeight = capsule.height / 2f;
        return Physics.Raycast(transform.position, Vector3.down, halfHeight + groundDistance, groundMask);
    }

    void OnMovement(InputValue value){
        moveInput = value.Get<Vector2>();
    }

    void MovePlayer(){
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction.Normalize();
        rb.linearVelocity = new Vector3(direction.x * moveSpeed, rb.linearVelocity.y, direction.z * moveSpeed);
    }

    void OnLook(InputValue value){
        lookInput = value.Get<Vector2>();
    }

    void HandleLook(){
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        camRotationX -= mouseY;
        camRotationX = Mathf.Clamp(camRotationX, -90, 90);
        cam.localRotation = Quaternion.Euler(camRotationX, 0, 0);

        transform.Rotate(Vector3.up * mouseX);
    }

    void OnAttack(){
        isHoldingAttack = true;
    }

    void OnAttackRelease(){
        isHoldingAttack = false;
    }

    void OnReload(){
        if(gun != null){
            gun.TryReload();
        }
    }

    void OnDrop(){
        if(gun != null){
            gun.Drop();
            gun = null;
        }
    }

}


