using Mirror;
using UnityEngine;

// 서버가 힐팩의 획득과 원소 차감, 회복을 처리
[DisallowMultipleComponent]
[RequireComponent(typeof(NetworkIdentity))]
[RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
public sealed class NetworkHealPack : NetworkBehaviour
{
    [SyncVar]
    private ElementType _requiredElement;

    [SyncVar]
    private int _elementCost;

    private int _healAmount;
    private bool _isConfigured;
    private bool _isCollected;

    private SphereCollider _pickupCollider;

    public ElementType RequiredElement => this._requiredElement;
    public int ElementCost => this._elementCost;

    private void Awake()
    {
        this._pickupCollider = this.GetComponent<SphereCollider>();
        this._pickupCollider.isTrigger = true;

        Rigidbody rigidbody = this.GetComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        rigidbody.useGravity = false;
    }

    // 생성 전에 호스트가 요구 원소와 설정 전달
    [Server]
    public bool ServerConfigure(ElementType requiredElement, HealPackSettings settings)
    {
        bool isSupportedElement =
            requiredElement == ElementType.Water
            || requiredElement == ElementType.Fire
            || requiredElement == ElementType.Grass
            || requiredElement == ElementType.Wind;

        if (this._isConfigured
            || !isSupportedElement
            || settings == null
            || settings.ElementCost <= 0
            || settings.HealAmount <= 0)
        {
            return false;
        }

        this._requiredElement = requiredElement;
        this._elementCost = settings.ElementCost;
        this._healAmount = settings.HealAmount;

        this._isCollected = false;
        this._isConfigured = true;

        return true;
    }

    [ServerCallback]
    private void OnTriggerStay(Collider other)
    {
        if (!this.isActiveAndEnabled
            || !this._isConfigured
            || this._isCollected)
        {
            return;
        }

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            this.TryCollect(health);
        }
    }

    // 회복 가능한 도망자만 획득
    [Server]
    private bool TryCollect(PlayerHealth health)
    {
        if (!this._isConfigured
            || this._isCollected
            || health == null
            || !health.isServer
            || health.IsDead
            || health.CurrentHealth <= 0
            || health.CurrentHealth >= health.MaxHealth)
        {
            return false;
        }

        GameStateManager gameState = GameStateManager.Instance;

        if (gameState == null || gameState.CurrentPhase != GamePhase.Playing)
        {
            return false;
        }

        PlayerRoleSync role = health.GetComponent<PlayerRoleSync>();

        PlayerInventory inventory =health.GetComponent<PlayerInventory>();

        if (role == null
            || !role.IsRunner
            || role.IsJailed
            || inventory == null
            || inventory.GetElementPoints(this._requiredElement) < this._elementCost)
        {
            return false;
        }

        // 차감 중 중복 획득 방지
        this._isCollected = true;

        if (!inventory.TrySpendElementPoints(this._requiredElement, this._elementCost))
        {
            this._isCollected = false;
            return false;
        }

        if (!health.TryHeal(this._healAmount))
        {
            inventory.AddElementPoints(this._requiredElement, this._elementCost);

            this._isCollected = false;
            return false;
        }

        this.ServerRemove();

        return true;
    }

    // 획득, 수명 만료와 무효 위치의 공통 제거
    [Server]
    public void ServerRemove()
    {
        if (!this._isConfigured)
        {
            return;
        }

        this._isConfigured = false;
        this._isCollected = true;
        this._pickupCollider.enabled = false;

        NetworkServer.Destroy(this.gameObject);
    }
}