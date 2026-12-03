using System.Collections.Generic;
using Mirror;
using UnityEngine;

// 호스트가 힐팩 생성 시각, 위치와 수명을 관리
//<summary>
//시작:               호스트가 기준 시각 기록
//처음 180초:         생성 대기
//이후 각 60초 구간:  생성 시각 한 번 추첨
//유효 위치 없음:	  같은 구간에서 2초마다 재시도
//구간 변경:	      이전 실패를 이월하지 않고 새로 추첨
//생성 성공:	      해당 구간에서는 추가 생성하지 않음
//생성 후 60초
//  || 바닥 제거
//  || 감옥 생성:	  힐팩 제거
//게임 종료:	      남은 힐팩 정리
//</summary>

[DisallowMultipleComponent]
[RequireComponent(typeof(NetworkIdentity))]
public sealed class HealPackSpawner : NetworkBehaviour
{
    [Tooltip("힐팩 생성과 회복 설정")]
    [SerializeField] private HealPackSettings _settings;

    [Tooltip("생성할 공통 힐팩")]
    [SerializeField] private NetworkHealPack _healPackPrefab;

    private static readonly ElementType[] RequiredElements =
    {
        ElementType.Water,
        ElementType.Fire,
        ElementType.Grass,
        ElementType.Wind
    };

    private readonly List<SpawnedHealPack> _spawnedHealPacks = new List<SpawnedHealPack>();

    private SphereCollider _pickupShape;

    private bool _hasStarted;
    private bool _hasSpawnedInWindow;

    private int _windowIndex = -1;

    private double _gameStartTime;
    private double _nextAttemptTime;

    private float _startDelay;
    private float _windowDuration;
    private float _retryInterval;
    private float _lifetime;

    private sealed class SpawnedHealPack
    {
        public NetworkHealPack Instance;
        public Tile GroundTile;
        public double ExpireTime;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        this._pickupShape = 
            this._healPackPrefab != null
            ? this._healPackPrefab.GetComponent<SphereCollider>()
            : null;

        if (!this.HasValidSettings())
        {
            Debug.LogError("힐팩 설정과 프리팹을 확인하세요", this);
            this.enabled = false;
            return;
        }

        this._startDelay = this._settings.SpawnStartDelay;
        this._windowDuration = this._settings.SpawnWindowDuration;
        this._retryInterval = this._settings.RetryInterval;
        this._lifetime = this._settings.Lifetime;
    }

    [ServerCallback]
    private void LateUpdate()
    {
        if (!this.isServer)
        {
            return;
        }

        GameStateManager gameState = GameStateManager.Instance;

        if (gameState == null
            || gameState.CurrentPhase != GamePhase.Playing)
        {
            if (this._hasStarted)
            {
                this.ClearSpawnedHealPacks();
                this._hasStarted = false;
                this._windowIndex = -1;
            }

            return;
        }

        double now = NetworkTime.time;

        if (!this._hasStarted)
        {
            this._hasStarted = true;
            this._gameStartTime = now;
        }

        this.RemoveInvalidHealPacks(now);

        double elapsed = now - this._gameStartTime - this._startDelay;

        if (elapsed < 0d)
        {
            return;
        }

        int windowIndex = (int)System.Math.Floor(elapsed / this._windowDuration);

        if (windowIndex != this._windowIndex)
        {
            this.BeginWindow(windowIndex);
        }

        if (this._hasSpawnedInWindow || now < this._nextAttemptTime)
        {
            return;
        }

        if (this.TrySpawnHealPack())
        {
            this._hasSpawnedInWindow = true;
        }
        else
        {
            this._nextAttemptTime = now + this._retryInterval;
        }
    }

    // 고정된 시간 구간마다 생성 시각 추첨
    private void BeginWindow(int windowIndex)
    {
        this._windowIndex = windowIndex;
        this._hasSpawnedInWindow = false;

        double windowStart = this._gameStartTime  + this._startDelay  + windowIndex * (double)this._windowDuration;

        double randomRatio = Random.Range(0, 1000000) / 1000000d;

        this._nextAttemptTime = windowStart + randomRatio * this._windowDuration;
    }

    private bool TrySpawnHealPack()
    {
        Tile[] tiles = FindObjectsByType<Tile>(FindObjectsSortMode.None);

        // 이번 프레임에 변경된 충돌 영역 반영
        Physics.SyncTransforms();

        // 타일을 중복 없이 무작위 순서로 검사
        for (int i = tiles.Length - 1; i >= 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Tile tile = tiles[randomIndex];
            tiles[randomIndex] = tiles[i];

            if (tile == null || tile.gameObject.scene != this.gameObject.scene)
            {
                continue;
            }

            BoxCollider groundCollider = tile.GetComponent<BoxCollider>();

            if (groundCollider == null)
            {
                continue;
            }

            // 초기 생성 좌표는 타일 중앙
            Vector3 candidatePosition = groundCollider.bounds.center;

            if (!HealPackPlacement.TryGetSpawnPosition(
                tile,
                candidatePosition,
                this._pickupShape,
                out Vector3 position))
            {
                continue;
            }

            ElementType requiredElement = RequiredElements[Random.Range(0, RequiredElements.Length)];

            NetworkHealPack instance = Instantiate(this._healPackPrefab, position,Quaternion.identity);

            if (!instance.ServerConfigure(requiredElement,this._settings))
            {
                Destroy(instance.gameObject);
                return false;
            }

            NetworkServer.Spawn(instance.gameObject);

            if (!instance.isServer)
            {
                Destroy(instance.gameObject);
                return false;
            }

            this._spawnedHealPacks.Add(new SpawnedHealPack
            {
                Instance = instance,
                GroundTile = tile,
                ExpireTime = NetworkTime.time + this._lifetime
            });

            return true;
        }

        return false;
    }

    // 획득된 힐팩 정리와 수명, 바닥 무효화 처리
    private void RemoveInvalidHealPacks(double now)
    {
        for (int i = this._spawnedHealPacks.Count - 1; i >= 0; i--)
        {
            SpawnedHealPack healPack = this._spawnedHealPacks[i];

            if (healPack.Instance == null)
            {
                this._spawnedHealPacks.RemoveAt(i);
                continue;
            }

            if (now >= healPack.ExpireTime
                || !HealPackPlacement.IsGroundValid(healPack.GroundTile))
            {
                healPack.Instance.ServerRemove();
                this._spawnedHealPacks.RemoveAt(i);
            }
        }
    }

    private void ClearSpawnedHealPacks()
    {
        if (NetworkServer.active)
        {
            foreach (SpawnedHealPack healPack in this._spawnedHealPacks)
            {
                if (healPack.Instance != null)
                {
                    healPack.Instance.ServerRemove();
                }
            }
        }

        this._spawnedHealPacks.Clear();
    }

    private bool HasValidSettings()
    {
        NetworkIdentity identity = this._healPackPrefab != null
            ? this._healPackPrefab.GetComponent<NetworkIdentity>()
            : null;

        return this._settings != null
            && this._healPackPrefab != null
            && this._pickupShape != null
            && identity != null
            && identity.assetId != 0
            && identity.sceneId == 0
            && this._settings.ElementCost > 0
            && this._settings.HealAmount > 0
            && this._settings.SpawnStartDelay >= 0f
            && !float.IsInfinity(this._settings.SpawnStartDelay)
            && IsPositiveFinite(this._settings.SpawnWindowDuration)
            && IsPositiveFinite(this._settings.RetryInterval)
            && IsPositiveFinite(this._settings.Lifetime)
            && IsPositiveFinite(this._pickupShape.radius);
    }

    private static bool IsPositiveFinite(float value)
    {
        return value > 0f && !float.IsInfinity(value);
    }

    public override void OnStopServer()
    {
        this.ClearSpawnedHealPacks();
        this._hasStarted = false;
        this._windowIndex = -1;

        base.OnStopServer();
    }
}