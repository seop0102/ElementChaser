using Mirror;
using UnityEngine;
using UnityEngine.UI;

// 본인 투명화 상태에 따른 화면 안개 표시
[DisallowMultipleComponent]
[RequireComponent(typeof(RawImage))]
public sealed class InvisibilityScreenEffect : MonoBehaviour
{
    [Tooltip("안개가 나타나는 시간")]
    [SerializeField, Min(0f)]
    private float _fadeInDuration = 0.2f;

    [Tooltip("안개가 사라지는 시간")]
    [SerializeField, Min(0f)]
    private float _fadeOutDuration = 0.2f;

    private RawImage _image;
    private PlayerInvisibility _invisibility;
    private PlayerRoleSync _playerRole;
    private PlayerHealth _playerHealth;

    private bool _isInvisible;
    private float _currentAlpha;

    private bool CanDisplayEffect =>
        NetworkClient.active
        && this._invisibility != null
        && this._invisibility.isLocalPlayer
        && this._invisibility.isActiveAndEnabled
        && this._playerRole != null
        && this._playerRole.IsRunner
        && !this._playerRole.IsJailed
        && this._playerHealth != null
        && !this._playerHealth.IsDead
        && this._playerHealth.CurrentHealth > 0
        && GameStateManager.Instance != null
        && GameStateManager.Instance.CurrentPhase == GamePhase.Playing;

    private void Awake()
    {
        this._image = this.GetComponent<RawImage>();
        this._image.raycastTarget = false;
        this.SetAlpha(0f);
    }

    private void OnEnable()
    {
        this.RefreshLocalPlayer();
    }

    private void LateUpdate()
    {
        this.RefreshLocalPlayer();

        if (!this.CanDisplayEffect)
        {
            this.SetAlpha(0f);
            return;
        }

        float targetAlpha = this._isInvisible ? 1f : 0f;

        float duration = this._isInvisible
            ? this._fadeInDuration
            : this._fadeOutDuration;

        float alpha = duration > 0f
            ? Mathf.MoveTowards(this._currentAlpha,targetAlpha,Time.unscaledDeltaTime / duration)
            : targetAlpha;

        this.SetAlpha(alpha);
    }

    // 씬 진입과 플레이어 교체에 맞춰 본인만 연결
    private void RefreshLocalPlayer()
    {
        NetworkIdentity localPlayer = NetworkClient.active
            ? NetworkClient.localPlayer
            : null;

        if (localPlayer == null)
        {
            if (this._invisibility != null)
            {
                this.ClearLocalPlayer();
            }
            return;
        }

        if (this._invisibility != null
            && this._invisibility.netIdentity == localPlayer)
        {
            return;
        }

        this.ClearLocalPlayer();

        this._invisibility =localPlayer.GetComponent<PlayerInvisibility>();

        this._playerRole =localPlayer.GetComponent<PlayerRoleSync>();

        this._playerHealth = localPlayer.GetComponent<PlayerHealth>();

        if (this._invisibility == null)
        {
            return;
        }

        this._invisibility.InvisibilityChanged += this.OnInvisibilityChanged;

        this.OnInvisibilityChanged(this._invisibility.IsInvisible);
    }

    private void OnInvisibilityChanged(bool isInvisible)
    {
        this._isInvisible = isInvisible;

        if (!this.CanDisplayEffect)
        {
            this.SetAlpha(0f);
        }
    }

    private void SetAlpha(float alpha)
    {
        this._currentAlpha = Mathf.Clamp01(alpha);

        if (this._image == null)
        {
            return;
        }

        Color color = this._image.color;
        color.a = this._currentAlpha;

        this._image.color = color;
        this._image.enabled = this._currentAlpha > 0f;
    }

    private void ClearLocalPlayer()
    {
        if (this._invisibility != null)
        {
            this._invisibility.InvisibilityChanged -=this.OnInvisibilityChanged;
        }

        this._invisibility = null;
        this._playerRole = null;
        this._playerHealth = null;
        this._isInvisible = false;

        this.SetAlpha(0f);
    }

    private void OnDisable()
    {
        this.ClearLocalPlayer();
    }
}