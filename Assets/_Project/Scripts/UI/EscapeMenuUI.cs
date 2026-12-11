using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject escapeMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject leaveConfirmPanel;

    public static bool IsMenuOpen { get; private set; }

    private bool isLeaving = false;

    private void Start()
    {
        isLeaving = false;
        CloseMenu();

        Debug.Log("[EscapeMenu] 초기화 완료");
    }

    private void Update()
    {
        if (isLeaving)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.backquoteKey.wasPressedThisFrame)
        {
            Debug.Log("[EscapeMenu] 메뉴 키 입력 감지");

            if (IsMenuOpen)
                CloseMenu();
            else
                OpenMenu();
        }
    }

    public void OpenMenu()
    {
        if (isLeaving)
            return;

        IsMenuOpen = true;

        escapeMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        leaveConfirmPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("[EscapeMenu] 메뉴 열림");
    }

    public void CloseMenu()
    {
        if (isLeaving)
            return;

        IsMenuOpen = false;

        escapeMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        leaveConfirmPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenSettings()
    {
        if (isLeaving)
            return;

        escapeMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
        leaveConfirmPanel.SetActive(false);
    }

    public void OpenLeaveConfirm()
    {
        if (isLeaving)
            return;

        escapeMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        leaveConfirmPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        OpenMenu();
    }

    public void OnClickLeaveGame()
    {
        if (isLeaving)
            return;

        if (SteamLobbyManager.Instance == null)
        {
            Debug.LogError("[EscapeMenu] SteamLobbyManager 없음!");
            return;
        }

        isLeaving = true;
        IsMenuOpen = true;

        escapeMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        leaveConfirmPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("[EscapeMenu] 게임 퇴장 요청");

        SteamLobbyManager.Instance.LeaveGameAsHost();
    }

    private void OnDestroy()
    {
        IsMenuOpen = false;
    }
}