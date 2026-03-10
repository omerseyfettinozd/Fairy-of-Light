using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class FairyController : NetworkBehaviour
{
    [Header("Uma Ayarlar")]
    public float flySpeed = 6f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private PlayerInput playerInput;
    private InputAction moveAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Peri yer ekiminden etkilenmesin
        rb.gravityScale = 0f;
        
        playerInput = GetComponent<PlayerInput>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            if (playerInput != null)
                playerInput.enabled = false;
        }
        else
        {
            if (playerInput != null)
            {
                moveAction = playerInput.actions["Move"];
            }
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }

        // Uma mekanii: Hem X hem Y ekseninde (Oyun bir 2D side-scroller olduu iin her yere uabilir)
        rb.linearVelocity = moveInput * flySpeed;

        // Karakter yönü
        if (moveInput.x > 0.01f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput.x < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);
    }
}
