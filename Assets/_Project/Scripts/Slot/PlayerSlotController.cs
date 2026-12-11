using System;
using Mirror;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerRoleSync))]
public class PlayerSlotController : NetworkBehaviour
{
    [Header("슬롯 설정")]
    [SerializeField]
    private SlotProbabilityTable _probabilityTable;

    [SerializeField]
    private SlotProbabilityTable _chaserProbabilityTable;

    [SerializeField, Min(0.1f)]
    private float _spinInterval = 3f;

    // 서버에서 관리하는 슬롯 상태
    private PlayerRoleSync _role;
    private SlotRoller _roller;
    private SlotRoller _chaserRoller;
    private PlayerInventory _inventory;
    private PlayerHealth _health;

    private bool _faulted;
    private bool _roundRunning;
    private int _roundId;
    private double _roundEndTime;

    // 정지 연출 완료 후 지급할 결과
    private bool _waitingForAnimation;
    private SlotResult _pendingResult;
    private double _animationDeadline;

    // 게임 상태 변경 확인
    private bool _hasPreviousState;
    private GameStateManager _previousGame;
    private GamePhase _previousPhase;
    private PlayerRole _previousRole;
    private bool _previousJailed;

    // 로컬 클라이언트에서 사용하는 슬롯 상태
    public bool IsSpinning { get; private set; }
    public int CurrentRoundId { get; private set; }
    public double RoundStartTime { get; private set; }
    public double RoundEndTime { get; private set; }

    public bool HasResult { get; private set; }
    public SlotResult LastResult { get; private set; }

    // 마지막으로 받은 결과에 해당하는 회차 번호
    public int LastResultRoundId { get; private set; }

    public event Action RoundStarted;
    public event Action RoundCancelled;
    public event Action<SlotResult> ResultReceived;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
        _inventory = GetComponent<PlayerInventory>();

        if (_inventory == null)
        {
            Debug.LogError(
                $"[Slot] {name}: PlayerInventory를 찾을 수 없습니다.",
                this);
        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        _role = GetComponent<PlayerRoleSync>();

        _faulted = false;
        _roundRunning = false;
        _roundId = 0;
        _roundEndTime = 0;

        _waitingForAnimation = false;
        _pendingResult = default;
        _animationDeadline = 0;

        _hasPreviousState = false;
        _previousGame = null;

        if (_probabilityTable == null || _role == null)
        {
            _faulted = true;

            Debug.LogError(
                $"[Slot] Player={netId}: " +
                "확률표 또는 PlayerRoleSync가 없습니다.",
                this);

            return;
        }

        _roller = new SlotRoller(_probabilityTable);

        // 술래 전용 확률표가 없으면 기존 확률표를 사용합니다.
        _chaserRoller = _chaserProbabilityTable != null
            ? new SlotRoller(_chaserProbabilityTable)
            : _roller;
    }

    [ServerCallback]
    private void LateUpdate()
    {
        GameStateManager game = GameStateManager.Instance;

        CheckStateChanges(game);

        if (!CanRun(game))
        {
            ServerCancelRound("실행 불가 상태");
            return;
        }

        // 마지막 릴의 정지 완료 알림을 기다립니다.
        if (_waitingForAnimation)
        {
            // 완료 알림이 오지 않으면 해당 회차를 취소합니다.
            if (NetworkTime.time >= _animationDeadline)
            {
                ServerCancelRound("슬롯 정지 완료 알림 시간 초과");
            }

            return;
        }

        if (!_roundRunning)
        {
            StartRound();
            return;
        }

        if (NetworkTime.time < _roundEndTime)
            return;

        CompleteRound();
    }

    [Server]
    private void CheckStateChanges(GameStateManager game)
    {
        if (_role == null)
            return;

        GamePhase currentPhase = game != null
            ? game.CurrentPhase
            : GamePhase.Waiting;

        PlayerRole currentRole = _role.Role;
        bool currentJailed = _role.IsJailed;

        if (_hasPreviousState)
        {
            bool gameChanged =
                game != _previousGame ||
                currentPhase != _previousPhase;

            bool roleChanged =
                currentRole != _previousRole;

            bool jailChanged =
                currentJailed != _previousJailed;

            if (gameChanged || roleChanged || jailChanged)
            {
                ServerCancelRound("게임/역할/감금 상태 변경");
            }
        }

        _previousGame = game;
        _previousPhase = currentPhase;
        _previousRole = currentRole;
        _previousJailed = currentJailed;
        _hasPreviousState = true;
    }

    private bool CanRun(GameStateManager game)
    {
        if (_faulted || _role == null || _roller == null)
            return false;

        if (_health == null ||
            _health.IsDead ||
            _health.CurrentHealth <= 0)
        {
            return false;
        }

        if (connectionToClient == null)
            return false;

        if (game == null ||
            game.CurrentPhase != GamePhase.Playing ||
            game.RemainingTime <= 0)
        {
            return false;
        }

        return _role.IsChaser || !_role.IsJailed;
    }

    [Server]
    private void StartRound()
    {
        if (float.IsNaN(_spinInterval) ||
            float.IsInfinity(_spinInterval) ||
            _spinInterval <= 0f)
        {
            _faulted = true;

            Debug.LogError(
                $"[Slot] Player={netId}: " +
                "추첨 주기는 유한한 양수여야 합니다.",
                this);

            return;
        }

        _roundId++;
        _roundRunning = true;

        double startTime = NetworkTime.time;
        _roundEndTime = startTime + _spinInterval;

        Debug.Log(
            $"[Slot][Server] Player={netId} " +
            $"Round={_roundId} Started " +
            $"Duration={_spinInterval:F1}s",
            this);

        TargetRoundStarted(
            connectionToClient,
            _roundId,
            startTime,
            _roundEndTime);
    }

    [Server]
    private void CompleteRound()
    {
        SlotResult result;

        try
        {
            // 서버에서 현재 역할에 맞는 확률표로 추첨합니다.
            result = _role.IsChaser ? _chaserRoller.Roll() : _roller.Roll();
        }
        catch (InvalidOperationException exception)
        {
            _faulted = true;
            ServerCancelRound("확률표 오류");

            Debug.LogError(exception.Message, this);
            return;
        }

        _roundRunning = false;

        // 서버에서 결과를 보관하고 정지 완료 알림을 기다립니다.
        _pendingResult = result;
        _waitingForAnimation = true;
        _animationDeadline = NetworkTime.time + 10.0;

        Debug.Log(
            $"[Slot][Server] Player={netId} " +
            $"Round={_roundId} ResultReady " +
            $"{result.First}/{result.Second}/{result.Third}",
            this);

        TargetRoundCompleted(
            connectionToClient,
            _roundId,
            result);
    }

    // 소유 클라이언트가 정지 연출을 마친 회차 번호를 전달합니다.
    [Command]
    public void CmdFinishSlotAnimation(int roundId)
    {
        if (!_waitingForAnimation || roundId != _roundId)
            return;

        GameStateManager game = GameStateManager.Instance;

        CheckStateChanges(game);

        if (!CanRun(game))
        {
            ServerCancelRound("보상 지급 전 실행 불가 상태");
            return;
        }

        FinishPendingReward();
    }

    [Server]
    private void FinishPendingReward()
    {
        if (!_waitingForAnimation)
            return;

        SlotResult result = _pendingResult;

        // 먼저 초기화하여 같은 회차의 중복 지급을 막습니다.
        _waitingForAnimation = false;
        _pendingResult = default;
        _animationDeadline = 0;

        ApplySlotReward(result);

        Debug.Log(
            $"[Slot][Server] Player={netId} " +
            $"Round={_roundId} RewardCompleted",
            this);
    }

    [Server]
    public void ServerCancelRound(string reason)
    {
        if (!_roundRunning && !_waitingForAnimation)
            return;

        _roundRunning = false;
        _roundEndTime = 0;

        _waitingForAnimation = false;
        _pendingResult = default;
        _animationDeadline = 0;

        Debug.Log(
            $"[Slot][Server] Player={netId} " +
            $"Round={_roundId} Cancelled: {reason}",
            this);

        if (connectionToClient != null)
        {
            TargetRoundCancelled(
                connectionToClient,
                _roundId);
        }
    }

    [TargetRpc]
    private void TargetRoundStarted(
        NetworkConnectionToClient target,
        int roundId,
        double startTime,
        double endTime)
    {
        CurrentRoundId = roundId;
        RoundStartTime = startTime;
        RoundEndTime = endTime;
        IsSpinning = true;

        Debug.Log(
            $"[Slot][Owner] Player={netId} " +
            $"Round={roundId} Started",
            this);

        RoundStarted?.Invoke();
    }

    [TargetRpc]
    private void TargetRoundCancelled(
        NetworkConnectionToClient target,
        int roundId)
    {
        if (roundId != CurrentRoundId)
            return;

        IsSpinning = false;
        RoundStartTime = 0;
        RoundEndTime = 0;

        Debug.Log(
            $"[Slot][Owner] Player={netId} " +
            $"Round={roundId} Cancelled",
            this);

        RoundCancelled?.Invoke();
    }

    [TargetRpc]
    private void TargetRoundCompleted(
        NetworkConnectionToClient target,
        int roundId,
        SlotResult result)
    {
        if (roundId != CurrentRoundId || !IsSpinning)
            return;

        IsSpinning = false;
        LastResult = result;
        LastResultRoundId = roundId;
        HasResult = true;

        Debug.Log(
            $"[Slot][Owner] Player={netId} " +
            $"Round={roundId} ResultReceived " +
            $"{result.First}/{result.Second}/{result.Third}",
            this);

        ResultReceived?.Invoke(result);
    }

    public override void OnStopServer()
    {
        _roundRunning = false;
        _roundEndTime = 0;

        _waitingForAnimation = false;
        _pendingResult = default;
        _animationDeadline = 0;

        _hasPreviousState = false;
        _previousGame = null;
        _roller = null;

        base.OnStopServer();
    }

    public override void OnStopClient()
    {
        IsSpinning = false;
        HasResult = false;
        CurrentRoundId = 0;
        RoundStartTime = 0;
        RoundEndTime = 0;
        LastResult = default;
        LastResultRoundId = 0;

        base.OnStopClient();
    }

    [Server]
    private void ApplySlotReward(SlotResult result)
    {
        if (_inventory == null)
        {
            Debug.LogError(
                "[Slot] 인벤토리가 없어 보상을 지급할 수 없습니다.",
                this);

            return;
        }

        CombinationResolver resolver = new CombinationResolver();

        CombinationResult reward = resolver.Evaluate(
            result.First,
            result.Second,
            result.Third);

        if (!reward.Success)
        {
            Debug.Log(
                $"[Slot] 보상 없음: " +
                $"{result.First}/{result.Second}/{result.Third}",
                this);

            return;
        }

        switch (reward.RewardType)
        {
            case CombinationRewardType.Item:
                _inventory.AddItem(
                    reward.Item,
                    reward.Amount);

                Debug.Log(
                    $"[Slot] 아이템 획득: " +
                    $"{reward.Item} x{reward.Amount}",
                    this);

                break;

            case CombinationRewardType.Element:
                _inventory.AddElementPoints(
                    reward.Element,
                    reward.Amount);

                Debug.Log(
                    $"[Slot] 원소 포인트 획득: " +
                    $"{reward.Element} +{reward.Amount}",
                    this);

                break;
        }
    }
}