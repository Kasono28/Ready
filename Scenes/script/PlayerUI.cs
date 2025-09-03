using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class PlayerUI : MonoBehaviour
{
    public Slider healthBar;
    public Slider staminaBar;

    // 플레이어 오브젝트의 NetworkVariable을 참조할 변수
    private PlayerMovement playerMovement;

    void Start()
    {
        // 플레이어 오브젝트를 찾아서 스크립트를 가져옵니다.
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (playerMovement != null)
        {
            // NetworkVariable의 값이 변경될 때마다 UI 슬라이더를 업데이트합니다.
            healthBar.value = playerMovement.health.Value;
            staminaBar.value = playerMovement.stamina.Value;
        }
    }
}