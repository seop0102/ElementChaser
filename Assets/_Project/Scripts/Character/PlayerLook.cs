
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerLook : NetworkBehaviour
{
    [SyncVar]
    private float syncedPitch = 0f;

    // 다른 플레이어가 관전할 때 사용할 회전값
    public float SyncedPitch => syncedPitch;

    [Command]
    private void CmdSyncPitch(float pitch)
    {
        syncedPitch = Mathf.Clamp(pitch, -90f, 90f);
    }

    [Header("마우스 감도")]
    public float mouseSensitivity = 0.1f;

    [Header("역할별 카메라 높이")]
    [SerializeField]
    private float chaserCameraHeightOffset = 0.35f;

    private Transform playerBody;
    private Camera playerCamera;
    private AudioListener audioListener;
    private PlayerRoleSync roleSync;

    private float xRotation = 0f;
    private bool isGameScene = false;

    // 기존 카메라 위치 저장
    private Vector3 originalCameraLocalPosition;

    // 역할 변경 시 카메라 위치 갱신
    private bool? lastIsChaser = null;

    // 원형 메뉴가 열려 있는 동안 카메라 회전 방지
    public bool isRadialMenuOpen = false;

    void Awake()
    {
        PlayerMovement movement =
            GetComponentInParent<PlayerMovement>();

        if (movement != null)
        {
            playerBody = movement.transform;
        }
        else
        {
            Debug.LogError(
                "[PlayerLook] PlayerMovement를 찾을 수 없습니다.",
                this
            );
        }

        roleSync = GetComponentInParent<PlayerRoleSync>();

        playerCamera = GetComponent<Camera>();
        audioListener = GetComponent<AudioListener>();

        // 프리팹에 설정된 기존 위치 저장
        originalCameraLocalPosition = transform.localPosition;

        // 네트워크 플레이어 활성화 전 카메라 비활성화
        if (playerCamera != null)
            playerCamera.enabled = false;

        if (audioListener != null)
            audioListener.enabled = false;
    }

    public override void OnStartLocalPlayer()
    {
        UpdateCameraState();
        UpdateCameraPosition();
    }

    public override void OnStartClient()
    {
        UpdateCameraState();
    }

    void OnEnable()
    {
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        UpdateCameraState();

        // 씬 변경 시 역할별 카메라 위치 재확인
        lastIsChaser = null;
    }

    // 술래와 도망자의 카메라 높이 구분
    private void UpdateCameraPosition()
    {
        if (!isLocalPlayer)
            return;

        bool isChaser =
            roleSync != null &&
            roleSync.IsChaser;

        // 역할이 그대로라면 위치 변경 생략
        if (lastIsChaser.HasValue &&
            lastIsChaser.Value == isChaser)
        {
            return;
        }

        lastIsChaser = isChaser;

        Vector3 cameraPosition =
            originalCameraLocalPosition;

        // 술래만 카메라 높이 증가
        if (isChaser)
        {
            cameraPosition.y += chaserCameraHeightOffset;
        }

        transform.localPosition = cameraPosition;

        Debug.Log(
            $"[PlayerLook] 역할: " +
            $"{(isChaser ? "Chaser" : "Runner")}, " +
            $"카메라 위치: {cameraPosition}"
        );
    }

    void UpdateCameraState()
    {
        isGameScene =
            SceneManager.GetActiveScene().name == "GameScene";

        bool enableFPS = isLocalPlayer && isGameScene;

        if (playerCamera != null)
            playerCamera.enabled = enableFPS;

        if (audioListener != null)
            audioListener.enabled = enableFPS;

        // 커서는 로컬 플레이어만 제어
        if (isLocalPlayer)
        {
            bool shouldLock =
                enableFPS &&
                !EscapeMenuUI.IsMenuOpen &&
                GameStateManager.Instance != null &&
                GameStateManager.Instance.CurrentPhase
                    != GamePhase.Finished;

            Cursor.lockState = shouldLock
                ? CursorLockMode.Locked
                : CursorLockMode.None;

            Cursor.visible = !shouldLock;
        }
    }

    void Update()
    {
        if (!isLocalPlayer)
            return;

        if (SceneManager.GetActiveScene().name != "GameScene")
            return;

        // 술래/도망자 역할에 따라 카메라 높이 갱신
        UpdateCameraPosition();

        // 네트워크 종료 실패 시 커서 잠금 해제 유지
        if (SteamLobbyManager.Instance != null &&
            SteamLobbyManager.Instance.IsShutdownFailed)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // ESC 메뉴가 열려 있으면 카메라 회전 방지
        if (EscapeMenuUI.IsMenuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        GameStateManager gameState =
            GameStateManager.Instance;

        if (gameState == null)
            return;

        // 게임 종료 시 마우스 잠금 해제
        if (gameState.CurrentPhase == GamePhase.Finished)
        {
            if (Cursor.lockState != CursorLockMode.None)
                Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;
            return;
        }

        // 게임 진행 중에만 카메라 회전 허용
        if (gameState.CurrentPhase != GamePhase.Playing)
            return;

        // 원형 메뉴가 열려 있으면 카메라 회전 중지
        if (isRadialMenuOpen)
            return;

        // FPS 마우스 잠금
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Mouse.current == null)
            return;

        Vector2 mouseDelta =
            Mouse.current.delta.ReadValue();

        float mouseX =
            mouseDelta.x * mouseSensitivity;

        float mouseY =
            mouseDelta.y * mouseSensitivity;

        xRotation -= mouseY;

        xRotation =
            Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }

        // 상하 회전값을 서버에 동기화
        if (Mathf.Abs(xRotation - syncedPitch) > 1f)
        {
            CmdSyncPitch(xRotation);
        }
    }
}
