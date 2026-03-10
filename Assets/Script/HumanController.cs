using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class HumanController : NetworkBehaviour
{
    [Header("Hareket Ayarlar")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Zemin Kontrol")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isGrounded;

    // Yalnzca yerel oyuncunun komutlarn okumak iin
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        
        // Eer bu obje bizim kontrolmzde deilse Input bileenini kapat.
        // Ama henz NetworkManager aktif olmayabilir, o yzden OnNetworkSpawn'da yapacaz.
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            // Sadece kendi karakterimizi kontrol etmeliyiz
            if (playerInput != null)
                playerInput.enabled = false;
        }
        else
        {
            // Input eylemlerini al
            if (playerInput != null)
            {
                moveAction = playerInput.actions["Move"];
                jumpAction = playerInput.actions["Jump"];
            }
        }
    }

    private void Update()
    {
        if (!IsOwner) return; // Sadece sahibiysek komut okuyalm

        // Zemin kontrol
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Zplama komutu
        if (jumpAction != null && jumpAction.triggered && isGrounded)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }

        // Sadece X ekseninde hareket (Platformer mant)
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        // Karakterin ynn dndrme
        if (moveInput.x > 0.01f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput.x < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }
}
