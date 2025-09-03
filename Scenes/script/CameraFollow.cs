using UnityEngine;
using Unity.Netcode;

public class CameraFollow : MonoBehaviour
{
    private Transform playerTransform;

    void Update()
    {
        // 네트워크가 준비되었을 때만 실행합니다.
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening)
        {
            return;
        }

        // 플레이어를 아직 찾지 못했다면 찾습니다.
        if (playerTransform == null)
        {
            foreach (NetworkObject obj in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
            {
                if (obj.IsOwner)
                {
                    playerTransform = obj.transform;
                    break;
                }
            }
        }

        // 플레이어를 찾았다면 카메라 위치를 업데이트합니다.
        if (playerTransform != null)
        {
            Vector3 newPosition = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
            transform.position = newPosition;
        }
    }
}