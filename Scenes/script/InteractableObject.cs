using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    // 유니티 인스펙터 창에서 드래그하여 연결할 상호작용 UI 패널
    public GameObject interactionPanel;

    // 플레이어가 근처에 있는지 확인하는 변수
    private bool isPlayerNearby = false;

    // 플레이어 이동을 제어하기 위해 PlayerMovement 스크립트 참조
    private PlayerMovement playerMovement;

    void Start()
    {
        // 게임 시작 시 UI 패널은 비활성화 상태로 시작
        if (interactionPanel != null)
        {
            interactionPanel.SetActive(false);
        }
    }

    void Update()
    {
        // 플레이어가 근처에 있고 F키를 누르면 UI를 토글 (켜기/끄기)
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F))
        {
            ToggleInteractionUI();
        }
    }

    // 상호작용 UI를 활성화/비활성화하고 플레이어 이동을 제어
    private void ToggleInteractionUI()
    {
        bool isActive = !interactionPanel.activeSelf;
        interactionPanel.SetActive(isActive);

        if (playerMovement != null)
        {
            if (isActive)
            {
                playerMovement.StopMovement();
            }
            else
            {
                playerMovement.AllowMovement();
            }
        }
    }

    // 플레이어가 콜라이더 범위에 들어왔을 때
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            playerMovement = other.GetComponent<PlayerMovement>();
        }
    }

    // 플레이어가 콜라이더 범위에서 벗어났을 때
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            // 플레이어가 멀어지면 UI 패널을 자동으로 닫고 이동 허용
            if (interactionPanel != null)
            {
                interactionPanel.SetActive(false);
            }
            if (playerMovement != null)
            {
                playerMovement.AllowMovement();
            }
        }
    }
}