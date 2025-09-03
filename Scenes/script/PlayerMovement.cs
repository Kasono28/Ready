using UnityEngine;
using Unity.Netcode;

public class PlayerMovement : NetworkBehaviour
{
    // 이동 속도와 점프 힘을 인스펙터 창에서 조절할 수 있습니다.
    public float moveSpeed = 2.0f;
    public float jumpForce = 5.0f;
    
    // 땅 감지를 위한 변수들
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;
    public NetworkVariable<float> health = new NetworkVariable<float>(100f);
    public NetworkVariable<float> stamina = new NetworkVariable<float>(100f);

    private bool isGrounded;
    private bool isMovementAllowed = true; // 이동 허용 여부를 판단하는 변수

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!IsOwner) return;

        isGrounded = IsGrounded();

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && isMovementAllowed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        // isMovementAllowed가 true일 때만 이동 코드가 실행됩니다.
        if (!IsOwner || !isMovementAllowed) return;

        float horizontalInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    
    // UI가 활성화될 때 호출되어 플레이어의 이동을 멈춥니다.
    public void StopMovement()
    {
        isMovementAllowed = false;
        rb.linearVelocity = Vector2.zero;
    }

    // UI가 비활성화될 때 호출되어 플레이어의 이동을 허용합니다.
    public void AllowMovement()
    {
        isMovementAllowed = true;
    }

    [ServerRpc]
    public void TakeDamageServerRpc(float damageAmount)
    {
        health.Value -= damageAmount;
        if (health.Value <= 0)
        {
            // 플레이어가 죽는 로직
        }
    }
}