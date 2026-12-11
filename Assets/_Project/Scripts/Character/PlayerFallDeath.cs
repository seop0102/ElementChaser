using Mirror;
using UnityEngine;

public class PlayerFallDeath : NetworkBehaviour
{
    [Header("낙사 설정")]
    [SerializeField] private float fallDeathY = -20f;

    private PlayerHealth playerHealth;

    public override void OnStartServer()
    {
        base.OnStartServer();

        playerHealth = GetComponent<PlayerHealth>();
    }

    [ServerCallback]
    private void Update()
    {
        if (playerHealth == null)
            return;

        // 이미 탈락한 플레이어 제외
        if (playerHealth.IsDead)
            return;

        // 낙사 판정
        if (transform.position.y <= fallDeathY)
        {
            Debug.Log(
                $"[낙사 탈락] Player {netId}"
            );

            playerHealth.ServerEliminate();
        }
    }
}