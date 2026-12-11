using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

// 입력은 로컬 플레이어가 보내고, 구조 판정은 서버가 담당한다.
[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerRoleSync))]
[RequireComponent(typeof(PlayerPrison))]
public class PlayerPrisonRescue : NetworkBehaviour
{
    [Header("구조 설정")]
    [SerializeField] private Key rescueKey = Key.R;
    [SerializeField, Min(0.1f)] private float rescueRange = 1.5f;
    [SerializeField, Min(0.1f)] private float rescueDuration = 5f;

    private PlayerHealth health;
    private PlayerRoleSync role;
    private PlayerPrison playerPrison;

    // 로컬 입력 상태.
    private uint localTargetId;
    private double nextSendTime;

    // 서버가 관리하는 구조 상태.
    private NetworkPrison serverTarget;
    private double rescueStartTime;
    private double lastHoldTime;
    private uint startDamageVersion;

    // 로컬 플레이어에게만 표시할 UI 상태.
    private NetworkPrison uiTarget;
    private double localRescueStartTime = -1d;
    private float localRescueDuration;
    private double uiHiddenUntil;

    // 취소 직후 들어오는 이전 입력 패킷을 서버에서도 막는다.
    private double serverRetryTime;

    public NetworkPrison UITarget => uiTarget;

    public bool IsShowingProgress =>
        localTargetId != 0 && localRescueStartTime >= 0d;

    public float UIProgress => IsShowingProgress
        ? Mathf.Clamp01(
            (float)((NetworkTime.time - localRescueStartTime)
                    / Mathf.Max(0.1f, localRescueDuration)))
        : 0f;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        role = GetComponent<PlayerRoleSync>();
        playerPrison = GetComponent<PlayerPrison>();
    }

    private void Update()
    {
        if (isLocalPlayer)
            UpdateLocalInput();

        if (isServer)
            UpdateServerRescue();
    }

    private bool CanRescue()
    {
        GameStateManager game = GameStateManager.Instance;

        return game != null &&
            game.CurrentPhase == GamePhase.Playing &&
            role.IsRunner &&
            !role.IsJailed &&
            !playerPrison.IsJailed &&
            !health.IsDead &&
            health.CurrentHealth > 0;
    }

    private void UpdateLocalInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (!Application.isFocused ||
            keyboard == null ||
            !CanRescue())
        {
            StopLocalRescue();
            uiTarget = null;
            return;
        }

        // 취소·완료·실패 후 0.5초 동안 안내를 숨긴다.
        if (NetworkTime.time < uiHiddenUntil)
        {
            uiTarget = null;
            return;
        }

        var key = keyboard[rescueKey];

        if (localTargetId != 0)
        {
            // 구조 중에는 처음 선택한 감옥을 계속 대상으로 삼는다.
            if (!key.isPressed ||
                uiTarget == null ||
                uiTarget.IsDropping ||
                uiTarget.RemainingTime <= 0d ||
                uiTarget.GetInteractionDistance(transform.position)
                    > rescueRange)
            {
                StopLocalRescue();
                return;
            }
        }
        else
        {
            uiTarget = FindNearestPrison();

            // 안내가 보여도 R을 새로 눌러야 구조를 시작한다.
            if (uiTarget == null || !key.wasPressedThisFrame)
                return;

            localTargetId = uiTarget.netId;
            localRescueStartTime = -1d;
            nextSendTime = 0d;
        }

        // 서버에 키를 계속 누르고 있음을 알린다.
        if (NetworkTime.time >= nextSendTime)
        {
            nextSendTime = NetworkTime.time + 0.1d;
            CmdHoldRescue(localTargetId);
        }
    }

    private NetworkPrison FindNearestPrison()
    {
        NetworkPrison nearest = null;
        float nearestDistance = rescueRange;

        foreach (NetworkIdentity identity in
                 NetworkClient.spawned.Values)
        {
            if (identity == null)
                continue;

            NetworkPrison prison =
                identity.GetComponent<NetworkPrison>();

            if (prison == null ||
                prison.IsDropping ||
                prison.RemainingTime <= 0d)
            {
                continue;
            }

            float distance =
                prison.GetInteractionDistance(transform.position);

            if (distance <= nearestDistance)
            {
                nearest = prison;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    private void StopLocalRescue()
    {
        if (localTargetId == 0)
            return;

        HideLocalRescueUI();
        CmdStopRescue();
    }

    private void HideLocalRescueUI()
    {
        localTargetId = 0;
        localRescueStartTime = -1d;
        uiTarget = null;
        uiHiddenUntil = NetworkTime.time + 0.5d;
    }

    // 서버가 구조를 시작한 시간을 구조자에게 알려준다.
    [TargetRpc]
    private void TargetRescueStarted(
        double startTime,
        float duration)
    {
        // 이미 키를 놓아서 취소했다면 늦게 도착한 응답은 무시한다.
        if (localTargetId == 0)
            return;

        localRescueStartTime = startTime;
        localRescueDuration = duration;
    }

    // 완료·거리 이탈·피격·입력 중단 시 구조자의 UI를 숨긴다.
    [TargetRpc]
    private void TargetRescueEnded()
    {
        HideLocalRescueUI();
    }

    [Command]
    private void CmdHoldRescue(uint prisonId)
    {
        if (NetworkTime.time < serverRetryTime)
            return;

        // 클라이언트가 보낸 대상과 거리를 서버에서도 검사한다.
        if (!NetworkServer.spawned.TryGetValue(
                prisonId, out NetworkIdentity identity))
        {
            ResetServerRescue();
            return;
        }

        NetworkPrison target =
            identity.GetComponent<NetworkPrison>();

        if (!IsValidTarget(target))
        {
            ResetServerRescue();
            return;
        }

        if (serverTarget != target)
        {
            serverTarget = target;
            rescueStartTime = NetworkTime.time;
            startDamageVersion = health.DamageVersion;

            TargetRescueStarted(rescueStartTime, rescueDuration);
        }

        lastHoldTime = NetworkTime.time;
    }

    [Command]
    private void CmdStopRescue()
    {
        ResetServerRescue();
    }

    private bool IsValidTarget(NetworkPrison target)
    {
        return CanRescue() &&
            target != null &&
            !target.IsDropping &&
            target.RemainingTime > 0d &&
            target.GetInteractionDistance(transform.position)
                <= rescueRange;
    }

    [Server]
    private void UpdateServerRescue()
    {
        if (serverTarget == null)
            return;

        // 거리 이탈, 피격, 입력 신호 중단 시 진행도를 초기화한다.
        if (!IsValidTarget(serverTarget) ||
            health.DamageVersion != startDamageVersion ||
            NetworkTime.time - lastHoldTime > 0.5d)
        {
            ResetServerRescue();
            return;
        }

        if (NetworkTime.time - rescueStartTime < rescueDuration)
            return;

        NetworkPrison rescuedPrison = serverTarget;
        ResetServerRescue();

        rescuedPrison.ServerRescueAll();
    }

    private void ResetServerRescue()
    {
        bool hadTarget = serverTarget != null;

        serverTarget = null;
        rescueStartTime = 0d;
        lastHoldTime = 0d;
        startDamageVersion = 0;

        if (hadTarget)
        {
            serverRetryTime = NetworkTime.time + 0.5d;
            TargetRescueEnded();
        }
    }
}