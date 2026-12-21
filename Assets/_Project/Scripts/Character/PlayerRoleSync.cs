
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerRoleSync : NetworkBehaviour
{
    [Header("역할별 외형")]
    [SerializeField] private Transform angelHalo;
    [SerializeField] private Transform devilHorns;

    [Header("캐릭터 모델")]
    [SerializeField] private Transform characterModel;
    [SerializeField] private Renderer bodyRenderer;

    [Header("역할별 머티리얼")]
    [SerializeField] private Material angelMaterial;
    [SerializeField] private Material devilMaterial;

    [Header("역할별 크기")]
    [SerializeField] private float chaserScale = 1.5f;

    private Vector3 originalModelScale;

    [SyncVar(hook = nameof(OnRoleChanged))]
    private PlayerRole role = PlayerRole.Runner;

    public PlayerRole Role => role;
    public bool IsChaser => role == PlayerRole.Chaser;
    public bool IsRunner => role == PlayerRole.Runner;

    [SyncVar(hook = nameof(OnJailChanged))]
    private bool isJailed = false;

    public bool IsJailed => isJailed;

    private Coroutine uiCoroutine;

    private void Awake()
    {
        if (characterModel != null)
            originalModelScale = characterModel.localScale;

        UpdateAppearance();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        UpdateAppearance();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        UpdateAppearance();
    }

    // 로컬 플레이어의 UI만 설정
    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshLocalUI();
    }

    public override void OnStopLocalPlayer()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (uiCoroutine != null)
        {
            StopCoroutine(uiCoroutine);
            uiCoroutine = null;
        }

        base.OnStopLocalPlayer();
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        if (scene.name == "GameScene")
            RefreshLocalUI();
    }

    private void RefreshLocalUI()
    {
        if (!isLocalPlayer)
            return;

        if (SceneManager.GetActiveScene().name != "GameScene")
            return;

        if (uiCoroutine != null)
            StopCoroutine(uiCoroutine);

        uiCoroutine = StartCoroutine(ApplyLocalUI());
    }

    private IEnumerator ApplyLocalUI()
    {
        // GameCanvas가 늦게 생성되는 경우에 대비
        for (int i = 0; i < 120; i++)
        {
            if (SceneManager.GetActiveScene().name != "GameScene")
                break;

            HitEffectUI hitEffect =
                FindFirstObjectByType<HitEffectUI>();

            ChaserUI chaserUI =
                FindFirstObjectByType<ChaserUI>();

            // 두 UI가 모두 준비될 때까지 대기
            if (hitEffect != null && chaserUI != null)
            {
                // 피격 UI: 술래 여부에 따른 피격 효과 제한
                hitEffect.SetRoleUI(IsChaser);

                // 술래 UI: 술래일 때만 상시 표시
                chaserUI.SetChaserVisible(IsChaser);

                Debug.Log(
                    $"[RoleUI] {name}: " +
                    (IsChaser ? "술래 UI 활성화" : "도망자 UI 활성화")
                );

                uiCoroutine = null;
                yield break;
            }

            yield return null;
        }

        uiCoroutine = null;
    }

    [Server]
    public void SetJailed(bool jailed)
    {
        isJailed = jailed;
    }

    private void OnJailChanged(
        bool oldValue,
        bool newValue)
    {
        Debug.Log(
            $"[감옥 상태 변경] {gameObject.name}: {newValue}"
        );
    }

    [Server]
    public void SetRole(PlayerRole newRole)
    {
        role = newRole;
        UpdateAppearance();

        // 호스트의 로컬 플레이어 UI도 갱신
        RefreshLocalUI();
    }

    private void OnRoleChanged(
        PlayerRole oldRole,
        PlayerRole newRole)
    {
        Debug.Log(
            $"[역할 변경] {gameObject.name}: " +
            $"{oldRole} → {newRole}"
        );

        UpdateAppearance();
        RefreshLocalUI();
    }

    private void UpdateAppearance()
    {
        // 1. 천사 링 / 악마 뿔
        if (angelHalo != null)
            angelHalo.gameObject.SetActive(IsRunner);

        if (devilHorns != null)
            devilHorns.gameObject.SetActive(IsChaser);

        // 2. 술래 모델 크기
        if (characterModel != null)
        {
            characterModel.localScale = IsChaser
                ? originalModelScale * chaserScale
                : originalModelScale;
        }

        // 3. 역할별 머티리얼
        if (bodyRenderer != null)
        {
            Material targetMaterial =
                IsChaser ? devilMaterial : angelMaterial;

            if (targetMaterial != null)
                bodyRenderer.sharedMaterial = targetMaterial;
        }
    }
}
